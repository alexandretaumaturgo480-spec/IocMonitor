using Cassandra.Mapping.Attributes;

namespace IocMonitor.Infrastructure.Data.Models;

[Table("historical_aggregates", Keyspace = "iocmonitor")]
public class HistoricalAggregateModel
{
    [PartitionKey(0)]
    [Column("device_id")]
    public string DeviceId { get; set; } = string.Empty;

    [PartitionKey(1)]
    [Column("aggregation_type")]
    public string AggregationType { get; set; } = string.Empty;

    [ClusteringKey(0)]
    [Column("time_bucket")]
    public DateTimeOffset TimeBucket { get; set; }

    [ClusteringKey(1)]
    [Column("metric_name")]
    public string MetricName { get; set; } = string.Empty;

    [Column("value")]
    public double Value { get; set; }

    [Column("count")]
    public int Count { get; set; }

    [Column("min_value")]
    public double? MinValue { get; set; }

    [Column("max_value")]
    public double? MaxValue { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}