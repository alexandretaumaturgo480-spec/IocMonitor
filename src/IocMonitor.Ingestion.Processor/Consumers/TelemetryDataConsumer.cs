using IocMonitor.Application.Commands.ProcessTelemetry;
using MassTransit;
using MediatR;
using ProcessTelemetry = IocMonitor.Application.Commands.ProcessTelemetry;
using PublishTelemetry = IocMonitor.Application.Commands.PublishTelemetry;

namespace IocMonitor.Ingestion.Processor.Consumers;

public class TelemetryDataConsumer : IConsumer<PublishTelemetry.TelemetryData>
{
    private readonly ILogger<TelemetryDataConsumer> _logger;
    private readonly IMediator _mediator;

    public TelemetryDataConsumer(
        ILogger<TelemetryDataConsumer> logger,
        IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<PublishTelemetry.TelemetryData> context)
    {
        var publishedTelemetry = context.Message;
        
        try
        {
            _logger.LogInformation(
                "Consuming telemetry data from device {DeviceId}. Metric: {Metric}, Value: {Value}, Timestamp: {Timestamp}",
                publishedTelemetry.DeviceId,
                publishedTelemetry.Metric,
                publishedTelemetry.Value,
                publishedTelemetry.Timestamp);
             
            if (context.Headers != null)
            {
                var messageId = context.Headers.TryGetHeader("MessageId", out var msgId) ? msgId : "N/A";
                var correlationId = context.Headers.TryGetHeader("CorrelationId", out var corrId) ? corrId : "N/A";
                
                _logger.LogDebug(
                    "Message headers - MessageId: {MessageId}, CorrelationId: {CorrelationId}",
                    messageId,
                    correlationId);
            }
             
            var processTelemetryData = new ProcessTelemetry.TelemetryData(
                publishedTelemetry.DeviceId,
                publishedTelemetry.Metric,
                publishedTelemetry.Value,
                publishedTelemetry.Timestamp,
                publishedTelemetry.Location
            );
             
            var command = new ProcessTelemetryCommand(
                processTelemetryData,
                CorrelationId: publishedTelemetry.CorrelationId
            );
            
            await _mediator.Send(command, context.CancellationToken);

            _logger.LogInformation(
                "Telemetry data processed successfully for device {DeviceId}",
                publishedTelemetry.DeviceId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing telemetry data from device {DeviceId}. Metric: {Metric}",
                publishedTelemetry.DeviceId,
                publishedTelemetry.Metric);
             
            throw;
        }
    }
}
