using Cassandra.Mapping.Attributes;

namespace IocMonitor.Infrastructure.Data.Cassandra.Models;

[Table("telemetry_raw", Keyspace = "iocmonitor")]
public class TelemetryRawCassandraModel
{
    [PartitionKey(0)]
    [Column("device_id")]
    public string DeviceId { get; set; } = string.Empty;

    [PartitionKey(1)]
    [Column("metric")]
    public string Metric { get; set; } = string.Empty;

    [ClusteringKey(0)]
    [Column("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [Column("value")]
    public double Value { get; set; }

    [Column("location")]
    public string? Location { get; set; }

    [Column("metadata")]
    public Dictionary<string, string> Metadata { get; set; } = new();
}