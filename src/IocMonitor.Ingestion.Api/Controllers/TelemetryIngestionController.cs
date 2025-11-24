using IocMonitor.Application.Commands.PublishTelemetry;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Net;

namespace IocMonitor.Ingestion.Api.Controllers;

/// <summary>
/// Controller para ingestão de dados de telemetria IoT
/// </summary>
[ApiController]
[Route("api/telemetry-ingestion")]
[Produces("application/json")]
public class TelemetryIngestionController : ControllerBase
{
    private readonly ILogger<TelemetryIngestionController> _logger;
    private readonly IMediator _mediator;

    private const int MaxDeviceIdLength = 100;
    private const int MaxMetricLength = 100;
    private const int MaxLocationLength = 200;
    private const int MaxFutureMinutes = 5;
    private const int MaxPastHours = 24;

    public TelemetryIngestionController(
        ILogger<TelemetryIngestionController> logger,
        IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    /// <summary>
    /// Recebe dados de telemetria de dispositivos IoT
    /// </summary>
    /// <param name="telemetryData">Dados de telemetria</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Resultado da operação</returns>
    /// <response code="202">Telemetria aceita para processamento</response>
    /// <response code="400">Dados de telemetria inválidos</response>
    /// <response code="500">Erro interno do servidor</response>
    [HttpPost("receive")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReceiveTelemetryAsync(
        [FromBody] TelemetryData telemetryData,
        CancellationToken cancellationToken)
    {
        var correlationId = telemetryData?.CorrelationId ?? Guid.NewGuid().ToString();

        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["DeviceId"] = telemetryData?.DeviceId ?? "unknown"
        });

        try
        {
            _logger.LogDebug("Receiving telemetry data from device {DeviceId}", telemetryData?.DeviceId);

            var validationResult = ValidateTelemetryData(telemetryData);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for device {DeviceId}: {Errors}",
                    telemetryData?.DeviceId,
                    string.Join(", ", validationResult.Errors));
                return BadRequest(new { errors = validationResult.Errors });
            }

            var command = new PublishTelemetryDataCommand(telemetryData!);
            await _mediator.Send(command, cancellationToken);

            _logger.LogInformation(
                "Telemetry accepted - Device: {DeviceId}, Metric: {Metric}, Value: {Value}, Timestamp: {Timestamp}",
                telemetryData!.DeviceId,
                telemetryData.Metric,
                telemetryData.Value,
                telemetryData.Timestamp);

            return Accepted(new
            {
                message = "Telemetry data accepted for processing",
                correlationId,
                deviceId = telemetryData.DeviceId,
                timestamp = DateTime.UtcNow
            });
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Request cancelled for device {DeviceId}", telemetryData?.DeviceId);
            return StatusCode((int)HttpStatusCode.RequestTimeout, new { error = "Request was cancelled" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error processing telemetry from device {DeviceId}",
                telemetryData?.DeviceId);

            return StatusCode((int)HttpStatusCode.InternalServerError, new
            {
                error = "An error occurred while processing telemetry data",
                correlationId
            });
        }
    }

    private ValidationResult ValidateTelemetryData(TelemetryData? telemetryData)
    {
        var errors = new List<string>();

        if (telemetryData == null)
        {
            errors.Add("Telemetry data is required");
            return ValidationResult.Invalid(errors);
        }

        if (string.IsNullOrWhiteSpace(telemetryData.DeviceId))
        {
            errors.Add("DeviceId is required and cannot be empty");
        }
        else if (telemetryData.DeviceId.Length > MaxDeviceIdLength)
        {
            errors.Add($"DeviceId cannot exceed {MaxDeviceIdLength} characters");
        }

        if (string.IsNullOrWhiteSpace(telemetryData.Metric))
        {
            errors.Add("Metric is required and cannot be empty");
        }
        else if (telemetryData.Metric.Length > MaxMetricLength)
        {
            errors.Add($"Metric cannot exceed {MaxMetricLength} characters");
        }

        if (double.IsNaN(telemetryData.Value))
        {
            errors.Add("Value cannot be NaN");
        }
        else if (double.IsInfinity(telemetryData.Value))
        {
            errors.Add("Value cannot be Infinity");
        }
        var now = DateTime.UtcNow;
        if (telemetryData.Timestamp == default)
        {
            errors.Add("Timestamp is required");
        }
        else if (telemetryData.Timestamp > now.AddMinutes(MaxFutureMinutes))
        {
            errors.Add($"Timestamp cannot be more than {MaxFutureMinutes} minutes in the future");
        }
        else if (telemetryData.Timestamp < now.AddHours(-MaxPastHours))
        {
            errors.Add($"Timestamp cannot be older than {MaxPastHours} hours");
        }

        if (!string.IsNullOrEmpty(telemetryData.Location) &&
            telemetryData.Location.Length > MaxLocationLength)
        {
            errors.Add($"Location cannot exceed {MaxLocationLength} characters");
        }

        return errors.Count == 0
            ? ValidationResult.Valid()
            : ValidationResult.Invalid(errors);
    }

    private class ValidationResult
    {
        public bool IsValid { get; init; }
        public List<string> Errors { get; init; } = new();

        public static ValidationResult Valid() => new() { IsValid = true };
        public static ValidationResult Invalid(List<string> errors) => new() { IsValid = false, Errors = errors };
    }
}


