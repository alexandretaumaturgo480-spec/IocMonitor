using IocMonitor.Domain.Base.Data;
using IocMonitor.Application.Services;
using IocMonitor.Domain.Entities;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using IocMonitor.Application.Commands.ProcessTelemetry.Specifications;

namespace IocMonitor.Application.Commands.ProcessTelemetry;

public sealed class ProcessTelemetryCommandHandler : IRequestHandler<ProcessTelemetryCommand, ProcessTelemetryResult>
{
    private readonly ILogger<ProcessTelemetryCommandHandler> _logger;
    private readonly IIdempotencyService _idempotencyService;
    private readonly IDbContextHandler _cassandraHandler;
    private readonly IDbContextHandler _sqlHandler;
    public ProcessTelemetryCommandHandler(
        ILogger<ProcessTelemetryCommandHandler> logger,
        IIdempotencyService idempotencyService,
        [FromKeyedServices(DatabaseProvider.Cassandra)] IDbContextHandler cassandraHandler,
        [FromKeyedServices(DatabaseProvider.SqlServer)] IDbContextHandler sqlHandler)
    {
        _logger = logger;
        _idempotencyService = idempotencyService;
        _cassandraHandler = cassandraHandler;
        _sqlHandler = sqlHandler;
    }

    public async Task<ProcessTelemetryResult> Handle(ProcessTelemetryCommand request, CancellationToken cancellationToken)
    {
        var telemetry = request.Data;
        var idempotencyKey = request.GetIdempotencyKey();

        _logger.LogInformation("Processing telemetry data for device {DeviceId} with idempotency key {IdempotencyKey}",
            telemetry.DeviceId, idempotencyKey);

        if (await AlreadyProcessedAsync(idempotencyKey, telemetry.DeviceId, cancellationToken))
            return BuildResult();

        await StoreTelemetryInCassandraAsync(telemetry, idempotencyKey, cancellationToken);

        var rule = await GetRuleAsync(Guid.Parse(telemetry.DeviceId), request.Data.Metric, cancellationToken);

        await EvaluateRuleAndNotifyAsync(request.Data, rule, cancellationToken);

        await MarkAsProcessedAsync(idempotencyKey, telemetry.DeviceId, cancellationToken);

        _logger.LogInformation("Telemetry data processed successfully for device {DeviceId}", telemetry.DeviceId);
        return BuildResult();
    }


    private async Task<bool> AlreadyProcessedAsync(string idempotencyKey, string deviceId, CancellationToken cancellationToken)
    {
        var wasProcessed = await _idempotencyService.IsProcessedAsync(idempotencyKey, cancellationToken);
        if (!wasProcessed)
            return false;

        _logger.LogInformation("Telemetry data already processed for device {DeviceId}", deviceId);
        return true;
    }

    private async Task StoreTelemetryInCassandraAsync(TelemetryData telemetry, string idempotencyKey, CancellationToken cancellationToken)
    {
        try
        {
            var metadata = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(idempotencyKey))
                metadata["idempotency_key"] = idempotencyKey;

            var telemetryRaw = new TelemetryRaw
            {
                DeviceId = Guid.Parse(telemetry.DeviceId),
                Metric = telemetry.Metric,
                Value = telemetry.Value,
                Timestamp = telemetry.Timestamp,
                Location = telemetry.Location,
                Metadata = metadata
            };

            await _cassandraHandler.AddAsync(telemetryRaw, cancellationToken);

            _logger.LogDebug(
                "Telemetry stored in Cassandra - Device: {DeviceId}, Metric: {Metric}, Value: {Value}, Timestamp: {Timestamp}",
                telemetry.DeviceId,
                telemetry.Metric,
                telemetry.Value,
                telemetry.Timestamp);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to store telemetry in Cassandra for device {DeviceId}", telemetry.DeviceId);
            throw;
        }
    }

    private async Task<RuleEntity> GetRuleAsync(Guid deviceId, string metric, CancellationToken cancellationToken)
    {
        var specification = new GetRulesForDeviceAndMetricSpecification(deviceId, metric);

        var rule = await _sqlHandler.FirstOrDefaultAsync(specification, cancellationToken);

        if (rule is null)
        {
            throw new InvalidOperationException($"No rule found for device {deviceId} and metric {metric}");
        }

        return rule;

    }

    private async Task EvaluateRuleAndNotifyAsync(
        TelemetryData telemetry,
        RuleEntity rule,
        CancellationToken cancellationToken)
    {

        bool conditionMet = false;

        var threshold = rule.Threshold;

        switch (rule.Comparison)
        {
            case RuleEntity.ERuleComparison.GreaterThan:
                conditionMet = telemetry.Value > threshold;
                break;
            case RuleEntity.ERuleComparison.GreaterThanOrEqual:
                conditionMet = telemetry.Value >= threshold;
                break;
            case RuleEntity.ERuleComparison.LessThan:
                conditionMet = telemetry.Value < threshold;
                break;
            case RuleEntity.ERuleComparison.LessThanOrEqual:
                conditionMet = telemetry.Value <= threshold;
                break;
            default:
                _logger.LogWarning("Unsupported rule comparison operator: {Operator}", rule.Comparison);
                return;
        }

        if (conditionMet)
        {
            _logger.LogWarning("RULE VIOLATION ({Severity}): Device {DeviceId} metric {Metric} value {Value} violated rule ({Comparison} {Threshold})",
                rule.Severity, telemetry.DeviceId, rule.Metric, telemetry.Value, rule.Comparison, rule.Threshold);

            await SaveAlertAsync(telemetry, rule, cancellationToken);
        }
        else
        {
            _logger.LogDebug("Rule {RuleId} for device {DeviceId} not violated.", rule.Id, telemetry.DeviceId);
        }
    }

    private async Task SaveAlertAsync(TelemetryData telemetry, RuleEntity rule, CancellationToken cancellationToken)
    {
        try
        {
            var alert = new AlertEntity
            {
                DeviceId = Guid.Parse(telemetry.DeviceId),
                Device = rule.Device!,
                Metric = telemetry.Metric,
                RuleId = rule.Id,
                Value = telemetry.Value,
                Severity = (AlertEntity.EAlertSeverity)(int)rule.Severity,
                TriggeredAt = DateTime.UtcNow
            };

            await _sqlHandler.AddAsync(alert, cancellationToken);

            _logger.LogInformation("Alert saved for device {DeviceId}, metric {Metric}, severity {Severity}",
                telemetry.DeviceId, telemetry.Metric, alert.Severity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save alert for device {DeviceId}", telemetry.DeviceId);
        }
    }

    private async Task MarkAsProcessedAsync(string idempotencyKey, string deviceId, CancellationToken cancellationToken)
    {
        await _idempotencyService.MarkAsProcessedAsync(
            idempotencyKey,
            new
            {
                Message = "Telemetry processed successfully",
                DeviceId = deviceId
            },
            TimeSpan.FromMinutes(30),
            cancellationToken);
    }

    private ProcessTelemetryResult BuildResult() => new ProcessTelemetryResult();
}