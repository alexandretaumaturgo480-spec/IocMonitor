using IocMonitor.Domain.Base.Domain;

namespace IocMonitor.Domain.Entities;

public class TelemetryRaw : Entity
{
    public Guid DeviceId { get; set; }
    public string Metric { get; set; } = string.Empty;
    public DateTimeOffset Timestamp { get; set; }
    public double Value { get; set; }
    public string? Location { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();

    public TelemetryRaw() { }

    public TelemetryRaw(Guid deviceId, string metric, double value, DateTimeOffset timestamp, string? location = null)
    {
        DeviceId = deviceId;
        Metric = metric;
        Value = value;
        Timestamp = timestamp;
        Location = location;
    }
}