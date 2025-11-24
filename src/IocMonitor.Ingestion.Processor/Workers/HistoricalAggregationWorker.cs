using IocMonitor.Domain.Base.Data;
using IocMonitor.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace IocMonitor.Ingestion.Processor.Workers;

public class HistoricalAggregationWorker : BackgroundService
{
    private readonly ILogger<HistoricalAggregationWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _interval;

    public HistoricalAggregationWorker(
        ILogger<HistoricalAggregationWorker> logger,
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _interval = TimeSpan.FromMinutes(configuration.GetValue<int>("AggregationWorker:IntervalMinutes", 5));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Historical Aggregation Worker started. Running every {Interval} minutes", _interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await AggregateHistoricalDataAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during historical data aggregation");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task AggregateHistoricalDataAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        
        var cassandraHandler = scope.ServiceProvider.GetRequiredKeyedService<IDbContextHandler>(DatabaseProvider.Cassandra);
        var sqlHandler = scope.ServiceProvider.GetRequiredKeyedService<IDbContextHandler>(DatabaseProvider.SqlServer);

        _logger.LogInformation("Starting historical data aggregation cycle at {Time}", DateTime.UtcNow);

        var endTime = DateTime.UtcNow;
        var startTime = endTime.AddMinutes(-_interval.TotalMinutes);

        var telemetries = await GetTelemetriesFromCassandraAsync(cassandraHandler, startTime, endTime, cancellationToken);

        if (!telemetries.Any())
        {
            _logger.LogInformation("No telemetry data found for aggregation period {StartTime} to {EndTime}", startTime, endTime);
            return;
        }

        var aggregates = CalculateAggregates(telemetries, startTime);

        await SaveAggregatesToSqlServerAsync(sqlHandler, aggregates, cancellationToken);

        _logger.LogInformation("Historical data aggregation completed. Processed {Count} aggregates", aggregates.Count);
    }

    private async Task<List<TelemetryRaw>> GetTelemetriesFromCassandraAsync(
        IDbContextHandler cassandraHandler,
        DateTime startTime,
        DateTime endTime,
        CancellationToken cancellationToken)
    {
        var specification = new TelemetryByTimeRangeSpecification(startTime, endTime);
        return await cassandraHandler.ToListAsync(specification, cancellationToken);
    }

    private class TelemetryByTimeRangeSpecification : SpecificationBase<TelemetryRaw>
    {
        private readonly DateTime _startTime;
        private readonly DateTime _endTime;

        public TelemetryByTimeRangeSpecification(DateTime startTime, DateTime endTime)
        {
            _startTime = startTime;
            _endTime = endTime;
        }

        public override Expression<Func<TelemetryRaw, bool>> ToExpression()
        {
            return t => t.Timestamp >= _startTime && t.Timestamp <= _endTime;
        }
    }

    private List<HistoricalAggregateEntity> CalculateAggregates(List<TelemetryRaw> telemetries, DateTime bucketTime)
    {
        var bucket = new DateTime(bucketTime.Year, bucketTime.Month, bucketTime.Day, bucketTime.Hour, 0, 0, DateTimeKind.Utc);

        var grouped = telemetries
            .GroupBy(t => new { t.DeviceId, t.Metric });

        var aggregates = new List<HistoricalAggregateEntity>();

        foreach (var group in grouped)
        {
            var values = group.Select(t => t.Value).ToList();

            aggregates.Add(new HistoricalAggregateEntity
            {
                DeviceId = group.Key.DeviceId,
                Device = null!,
                Metric = group.Key.Metric,
                Bucket = bucket,
                Min = values.Min(),
                Max = values.Max(),
                Avg = values.Average(),
                Count = values.Count,
                Aggregate = values.Sum()
            });
        }

        return aggregates;
    }

    private async Task SaveAggregatesToSqlServerAsync(
        IDbContextHandler sqlHandler,
        List<HistoricalAggregateEntity> aggregates,
        CancellationToken cancellationToken)
    {
        foreach (var aggregate in aggregates)
        {
            try
            {
                await sqlHandler.AddAsync(aggregate, cancellationToken);
                
                _logger.LogDebug(
                    "Saved aggregate for Device {DeviceId}, Metric {Metric}, Bucket {Bucket} - Min: {Min}, Max: {Max}, Avg: {Avg}, Count: {Count}",
                    aggregate.DeviceId,
                    aggregate.Metric,
                    aggregate.Bucket,
                    aggregate.Min,
                    aggregate.Max,
                    aggregate.Avg,
                    aggregate.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save aggregate for Device {DeviceId}, Metric {Metric}", aggregate.DeviceId, aggregate.Metric);
            }
        }
    }
}
