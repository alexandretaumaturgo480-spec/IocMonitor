using IocMonitor.Application.Commands.PublishTelemetry;

namespace IocMonitor.Application.Commands.ProcessTelemetry;

public sealed record TelemetryData(string DeviceId, string Metric, double Value, DateTime Timestamp, string Location = "") :
    TelemetryDataBase(DeviceId, Metric, Value, Timestamp, Location);
