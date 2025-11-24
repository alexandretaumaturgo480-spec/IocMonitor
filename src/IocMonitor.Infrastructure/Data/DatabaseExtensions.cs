using Cassandra;
using IocMonitor.Domain.Base.Data;
using IocMonitor.Infrastructure.Data.Cassandra;
using IocMonitor.Infrastructure.Data.Configuration;
using IocMonitor.Infrastructure.Data.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IocMonitor.Infrastructure.Data;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSection = configuration.GetSection("Database");
        var databaseSettings = new DatabaseSettings();
        databaseSection.Bind(databaseSettings);
        services.Configure<DatabaseSettings>(options => databaseSection.Bind(options));

        services.AddDbContext<SqlServerDbContext>(options =>
        {
            options.UseSqlServer(databaseSettings.SqlServer.ConnectionString, sqlOptions =>
            {
                sqlOptions.CommandTimeout(databaseSettings.SqlServer.CommandTimeout);
                
                if (databaseSettings.SqlServer.EnableRetryOnFailure)
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: databaseSettings.SqlServer.MaxRetryCount,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                }
            });
            
            if (databaseSettings.SqlServer.EnableSensitiveDataLogging)
            {
                options.EnableSensitiveDataLogging();
            }
            
            options.EnableDetailedErrors();
        });

        services.AddSingleton<ICluster>(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<ICluster>>();
            var settings = provider.GetRequiredService<IOptions<DatabaseSettings>>().Value.Cassandra;
            
            var clusterBuilder = Cluster.Builder()
                .AddContactPoints(settings.ContactPoints)
                .WithPort(settings.Port)
                .WithSocketOptions(new SocketOptions()
                    .SetConnectTimeoutMillis(settings.ConnectionTimeout)
                    .SetReadTimeoutMillis(30000))
                .WithQueryOptions(new QueryOptions()
                    .SetConsistencyLevel(ConsistencyLevel.LocalQuorum)
                    .SetPageSize(5000));

            if (!string.IsNullOrEmpty(settings.LocalDatacenter))
            {
                clusterBuilder.WithLoadBalancingPolicy(new DCAwareRoundRobinPolicy(settings.LocalDatacenter));
            }

            if (!string.IsNullOrEmpty(settings.Username))
            {
                clusterBuilder.WithCredentials(settings.Username, settings.Password);
            }

            var cluster = clusterBuilder.Build();
            
            logger.LogInformation("Cassandra cluster configured with contact points: {ContactPoints}, Keyspace: {Keyspace}", 
                string.Join(", ", settings.ContactPoints), settings.Keyspace);
            
            return cluster;
        });

        services.AddScoped<ISession>(provider =>
        {
            var cluster = provider.GetRequiredService<ICluster>();
            var settings = provider.GetRequiredService<IOptions<DatabaseSettings>>().Value.Cassandra;
            var logger = provider.GetRequiredService<ILogger<ISession>>();
            
            try
            {
                var session = cluster.Connect(settings.Keyspace);
                logger.LogDebug("Connected to Cassandra keyspace: {Keyspace}", settings.Keyspace);
                return session;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to connect to Cassandra keyspace: {Keyspace}", settings.Keyspace);
                throw;
            }
        });

        services.AddKeyedScoped<IDbContextHandler, SqlServerDbContextHandler>(DatabaseProvider.SqlServer);
        services.AddKeyedScoped<ITransactionalHandler, SqlServerTransactionalHandler>(DatabaseProvider.SqlServer);
        services.AddKeyedScoped<IDbContextHandler, CassandraDbContextHandler>(DatabaseProvider.Cassandra);

        return services;
    }

    public static async Task InitializeDatabasesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        
        var sqlContext = scope.ServiceProvider.GetRequiredService<SqlServerDbContext>();
        await sqlContext.Database.EnsureCreatedAsync();
        
        var cassandraSession = scope.ServiceProvider.GetRequiredService<ISession>();
        await InitializeCassandraSchemaAsync(cassandraSession);
    }

    private static async Task InitializeCassandraSchemaAsync(ISession session)
    {
        var createKeyspace = @"
            CREATE KEYSPACE IF NOT EXISTS iocmonitor 
            WITH replication = {'class': 'SimpleStrategy', 'replication_factor': 3}";
        
        await session.ExecuteAsync(new SimpleStatement(createKeyspace));
        
        var createTelemetryTable = @"
            CREATE TABLE IF NOT EXISTS iocmonitor.telemetry_raw (
                device_id text,
                timestamp timestamp,
                metric_name text,
                numeric_value double,
                unit text,
                metadata map<text, text>,
                correlation_id text,
                idempotency_key text,
                created_at timestamp,
                PRIMARY KEY (device_id, timestamp, metric_name)
            ) WITH CLUSTERING ORDER BY (timestamp DESC, metric_name ASC)
            AND compaction = {'class': 'TimeWindowCompactionStrategy', 'compaction_window_unit': 'DAYS', 'compaction_window_size': 1}
            AND default_time_to_live = 2592000";
        
        await session.ExecuteAsync(new SimpleStatement(createTelemetryTable));
        
        var createAggregatesTable = @"
            CREATE TABLE IF NOT EXISTS iocmonitor.historical_aggregates (
                device_id text,
                aggregation_type text,
                time_bucket timestamp,
                metric_name text,
                value double,
                count int,
                min_value double,
                max_value double,
                created_at timestamp,
                PRIMARY KEY ((device_id, aggregation_type), time_bucket, metric_name)
            ) WITH CLUSTERING ORDER BY (time_bucket DESC, metric_name ASC)
            AND compaction = {'class': 'TimeWindowCompactionStrategy', 'compaction_window_unit': 'DAYS', 'compaction_week_size': 7}";
        
        await session.ExecuteAsync(new SimpleStatement(createAggregatesTable));
        
        var createIdempotencyIndex = @"
            CREATE INDEX IF NOT EXISTS idx_telemetry_idempotency 
            ON iocmonitor.telemetry_raw (idempotency_key)";
        
        await session.ExecuteAsync(new SimpleStatement(createIdempotencyIndex));
    }
}