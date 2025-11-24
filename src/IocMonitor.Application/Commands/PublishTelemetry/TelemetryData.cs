namespace IocMonitor.Application.Commands.PublishTelemetry;

public record TelemetryData(
    string DeviceId,
    string Metric,
    double Value,
    DateTime Timestamp,
    string Location = "",
    string? CorrelationId = null
) : TelemetryDataBase(DeviceId, Metric, Value, Timestamp, Location, CorrelationId);
