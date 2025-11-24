namespace IocMonitor.Application.Commands.PublishTelemetry;

public abstract record TelemetryDataBase(
     string DeviceId,
    string Metric, double Value,
    DateTime Timestamp,
    string Location = "",
    string? CorrelationId = null);