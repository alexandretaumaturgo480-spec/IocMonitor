using Cassandra.Mapping.Attributes;

namespace IocMonitor.Infrastructure.Data.Models;

[Table("raw_telemetry", Keyspace = "iocmonitor")]
public class RawTelemetryModel
{
    [PartitionKey]
    [Column("device_id")]
    public string DeviceId { get; set; } = string.Empty;

    [ClusteringKey]
    [Column("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [Column("metrics")]
    public Dictionary<string, string> Metrics { get; set; } = new();

    [Column("location")]
    public string Location { get; set; } = string.Empty;

    [Column("correlation_id")]
    public string? CorrelationId { get; set; }

    [Column("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}