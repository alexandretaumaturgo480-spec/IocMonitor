using IocMonitor.Domain.Base.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Application.Commands.PublishTelemetry;

public sealed class PublishTelemetryDataCommandHandler : IRequestHandler<PublishTelemetryDataCommand>
{
    private readonly ILogger<PublishTelemetryDataCommandHandler> _logger;
    private readonly IMessagePublisher _messagePublisher;

    public PublishTelemetryDataCommandHandler(
        ILogger<PublishTelemetryDataCommandHandler> logger, 
        IMessagePublisher messagePublisher)
    {
        _logger = logger;
        _messagePublisher = messagePublisher;
    }

    public async Task Handle(PublishTelemetryDataCommand request, CancellationToken cancellationToken)
    {
        var telemetry = request.Telemetry;
        
        _logger.LogDebug("Publishing telemetry data for device {DeviceId}", telemetry.DeviceId);
        
        var headers = BuildMessageHeaders(telemetry);
        await PublishTelemetryAsync(telemetry, headers, cancellationToken);
        
        _logger.LogDebug("Telemetry data published successfully for device {DeviceId}", telemetry.DeviceId);
    }

    private static Dictionary<string, object> BuildMessageHeaders(TelemetryData telemetry)
    {
        var headers = new Dictionary<string, object>
        {
            ["DeviceId"] = telemetry.DeviceId,
            ["Location"] = telemetry.Location,
            ["Timestamp"] = telemetry.Timestamp.ToString("O"),
            ["MessageId"] = Guid.NewGuid().ToString()
        };

        if (!string.IsNullOrEmpty(telemetry.CorrelationId))
        {
            headers["CorrelationId"] = telemetry.CorrelationId;
        }

        return headers;
    }
     
    private async Task PublishTelemetryAsync(
        TelemetryData telemetry,
        Dictionary<string, object> headers,
        CancellationToken cancellationToken)
    {
        var topic = $"telemetry.{telemetry.DeviceId}";
        await _messagePublisher.PublishAsync(telemetry, new MessageOptions
        {
            Headers = headers,
            Persistent = true,
            TimeToLive = TimeSpan.FromHours(1),
            Topic = topic,
            Delay = null,
            Priority = 5,   
            RetryCount = 3

        }, cancellationToken);
    }

}
