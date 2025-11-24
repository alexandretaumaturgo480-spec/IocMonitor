using Cassandra;
using Cassandra.Mapping;
using IocMonitor.Domain.Base.Data;
using IocMonitor.Domain.Base.Domain;
using IocMonitor.Domain.Entities;
using IocMonitor.Infrastructure.Data.Cassandra.Models;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Infrastructure.Data.Cassandra;

public class CassandraDbContextHandler : IDbContextHandler
{
    private readonly ISession _session;
    private readonly ILogger<CassandraDbContextHandler> _logger;
    private readonly IMapper _mapper;

    public CassandraDbContextHandler(ISession session, ILogger<CassandraDbContextHandler> logger)
    {
        _session = session;
        _logger = logger;
        _mapper = new Mapper(_session);

        ConfigureMappings();
    }

    private void ConfigureMappings()
    {

    }

    public async Task<List<T>> ToListAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing ToListAsync for {EntityType} in Cassandra", typeof(T).Name);

        var tableName = GetTableName<T>();
        var cql = $"SELECT * FROM {tableName}";

        var result = await _mapper.FetchAsync<T>(cql).ConfigureAwait(false);

        var expression = specification.ToExpression();
        var compiled = expression.Compile();

        return result.Where(compiled).ToList();
    }

    public async Task<T?> FirstOrDefaultAsync<T>(ISpecification<T> specification, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Executing FirstOrDefaultAsync for {EntityType} in Cassandra", typeof(T).Name);

        var results = await ToListAsync(specification, cancellationToken);
        return results.FirstOrDefault();
    }

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Adding entity of type {EntityType} to Cassandra", typeof(T).Name);

        if (entity is TelemetryRaw telemetryRaw)
        {
            var cassandraModel = MapToCassandraModel(telemetryRaw);
            await _mapper.InsertAsync(cassandraModel).ConfigureAwait(false);
        }
        else
        {
            await _mapper.InsertAsync(entity).ConfigureAwait(false);
        }
    }

    public async Task UpdateAsync<T>(T entity, CancellationToken cancellationToken = default) where T : Entity
    {
        _logger.LogDebug("Updating entity of type {EntityType} in Cassandra", typeof(T).Name);

        await _mapper.UpdateAsync(entity).ConfigureAwait(false);
    }

    private static string GetTableName<T>()
    {
        var typeName = typeof(T).Name;
        if (typeName.EndsWith("Entity"))
        {
            typeName = typeName[..^6];
        }

        return typeName.ToLowerInvariant() + "s";
    }

    private static TelemetryRawCassandraModel MapToCassandraModel(TelemetryRaw domainEntity)
    {
        return new TelemetryRawCassandraModel
        {
            DeviceId = domainEntity.DeviceId.ToString(),
            Metric = domainEntity.Metric,
            Value = domainEntity.Value,
            Timestamp = domainEntity.Timestamp,
            Location = domainEntity.Location,
            Metadata = domainEntity.Metadata
        };
    }

    private class TelemetryRawCassandraMapping : Map<TelemetryRawCassandraModel>
    {
        public TelemetryRawCassandraMapping()
        {
            TableName("telemetry_raw");
            KeyspaceName("iocmonitor");
            PartitionKey(t => t.DeviceId, t => t.Metric);
            ClusteringKey(t => t.Timestamp, SortOrder.Descending);
            Column(t => t.DeviceId, cm => cm.WithName("device_id"));
            Column(t => t.Timestamp, cm => cm.WithName("timestamp"));
            Column(t => t.Metric, cm => cm.WithName("metric"));
            Column(t => t.Value, cm => cm.WithName("value"));
            Column(t => t.Location, cm => cm.WithName("location"));
            Column(t => t.Metadata, cm => cm.WithName("metadata"));
        }
    }
}