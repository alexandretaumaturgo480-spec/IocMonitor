using Cassandra;
using IocMonitor.Domain.Entities;
using IocMonitor.Infrastructure.Data.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Infrastructure.Data;

public static class InitialDbCreation
{
    public static async Task InitializeDatabasesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<SqlServerDbContext>>();

        try
        {
            await ApplySqlServerMigrationsAsync(scope.ServiceProvider, logger);
            
            await SeedSqlServerDataAsync(scope.ServiceProvider, logger);
            
            await InitializeCassandraSchemaAsync(scope.ServiceProvider, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during database initialization");
            throw;
        }
    }

    private static async Task ApplySqlServerMigrationsAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        logger.LogInformation("Applying SQL Server migrations...");
        
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SqlServerDbContext>();
        await context.Database.MigrateAsync();
        
        logger.LogInformation("SQL Server migrations applied successfully");
    }

    private static async Task SeedSqlServerDataAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        logger.LogInformation("Seeding SQL Server data...");
        
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SqlServerDbContext>();
        
        if (await context.Devices.AnyAsync())
        {
            logger.LogInformation("SQL Server data already seeded, skipping...");
            return;
        }

        var devices = new List<DeviceEntity>
        {
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440001"),
                Name = "Temperature Sensor 01",
                Description = "Main production line temperature sensor",
                Location = "Factory Floor - Section A",
                DeviceType = "TemperatureSensor",
                Manufacturer = "SensorTech",
                Model = "TS-1000",
                SerialNumber = "TS1000-001",
                Properties = new Dictionary<string, string> { { "accuracy", "±0.5°C" }, { "range", "-50 to 150°C" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440002"),
                Name = "Temperature Sensor 02",
                Description = "Backup temperature sensor",
                Location = "Factory Floor - Section A",
                DeviceType = "TemperatureSensor",
                Manufacturer = "SensorTech",
                Model = "TS-1000",
                SerialNumber = "TS1000-002",
                Properties = new Dictionary<string, string> { { "accuracy", "±0.5°C" }, { "range", "-50 to 150°C" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440003"),
                Name = "Temperature Sensor 03",
                Description = "Cold storage temperature monitor",
                Location = "Warehouse - Cold Storage",
                DeviceType = "TemperatureSensor",
                Manufacturer = "SensorTech",
                Model = "TS-2000",
                SerialNumber = "TS2000-001",
                Properties = new Dictionary<string, string> { { "accuracy", "±0.3°C" }, { "range", "-80 to 50°C" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440004"),
                Name = "Temperature Sensor 04",
                Description = "Office HVAC temperature sensor",
                Location = "Office Building - Floor 3",
                DeviceType = "TemperatureSensor",
                Manufacturer = "ClimateControl",
                Model = "CC-100",
                SerialNumber = "CC100-001",
                Properties = new Dictionary<string, string> { { "accuracy", "±1.0°C" }, { "range", "0 to 50°C" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440005"),
                Name = "Pressure Sensor 01",
                Description = "Hydraulic system pressure monitor",
                Location = "Factory Floor - Section B",
                DeviceType = "PressureSensor",
                Manufacturer = "IndustrialSensors",
                Model = "PS-500",
                SerialNumber = "PS500-001",
                Properties = new Dictionary<string, string> { { "accuracy", "±1%" }, { "range", "0 to 1000 bar" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440006"),
                Name = "Pressure Sensor 02",
                Description = "Pneumatic system pressure monitor",
                Location = "Factory Floor - Section C",
                DeviceType = "PressureSensor",
                Manufacturer = "IndustrialSensors",
                Model = "PS-300",
                SerialNumber = "PS300-001",
                Properties = new Dictionary<string, string> { { "accuracy", "±2%" }, { "range", "0 to 10 bar" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440007"),
                Name = "Vibration Sensor 01",
                Description = "Main motor vibration monitor",
                Location = "Factory Floor - Motor Room",
                DeviceType = "VibrationSensor",
                Manufacturer = "VibrationTech",
                Model = "VT-200",
                SerialNumber = "VT200-001",
                Properties = new Dictionary<string, string> { { "frequency_range", "1-10000 Hz" }, { "sensitivity", "100 mV/g" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440008"),
                Name = "Vibration Sensor 02",
                Description = "Backup motor vibration monitor",
                Location = "Factory Floor - Motor Room",
                DeviceType = "VibrationSensor",
                Manufacturer = "VibrationTech",
                Model = "VT-200",
                SerialNumber = "VT200-002",
                Properties = new Dictionary<string, string> { { "frequency_range", "1-10000 Hz" }, { "sensitivity", "100 mV/g" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440009"),
                Name = "Energy Meter 01",
                Description = "Main power consumption monitor",
                Location = "Electrical Room - Main",
                DeviceType = "EnergyMeter",
                Manufacturer = "PowerMonitor",
                Model = "PM-1000",
                SerialNumber = "PM1000-001",
                Properties = new Dictionary<string, string> { { "accuracy", "Class 1" }, { "phases", "3" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440010"),
                Name = "Energy Meter 02",
                Description = "HVAC power consumption monitor",
                Location = "Electrical Room - HVAC",
                DeviceType = "EnergyMeter",
                Manufacturer = "PowerMonitor",
                Model = "PM-500",
                SerialNumber = "PM500-001",
                Properties = new Dictionary<string, string> { { "accuracy", "Class 1" }, { "phases", "3" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440011"),
                Name = "IoT Gateway 01",
                Description = "Main communication gateway",
                Location = "Server Room",
                DeviceType = "Gateway",
                Manufacturer = "NetworkDevices",
                Model = "ND-GW1000",
                SerialNumber = "NDGW1000-001",
                Properties = new Dictionary<string, string> { { "protocols", "MQTT, HTTP, ModbusTCP" }, { "max_devices", "1000" } },
                Status = DeviceStatus.Online,
                StatusReason = "Operating normally",
                LastSeen = DateTimeOffset.UtcNow,
                LastStatusChange = DateTimeOffset.UtcNow
            }
        };

        await context.Devices.AddRangeAsync(devices);

        var rules = new List<RuleEntity>
        {
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440001"),
                Metric = "temperature",
                Threshold = 80.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Critical,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440001"),
                Metric = "temperature",
                Threshold = 0.0,
                Comparison = RuleEntity.ERuleComparison.LessThan,
                Severity = RuleEntity.EAlertSeverity.Warning,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440003"),
                Metric = "temperature",
                Threshold = -20.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Critical,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440005"),
                Metric = "pressure",
                Threshold = 900.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Critical,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440005"),
                Metric = "pressure",
                Threshold = 50.0,
                Comparison = RuleEntity.ERuleComparison.LessThan,
                Severity = RuleEntity.EAlertSeverity.Warning,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440007"),
                Metric = "vibration",
                Threshold = 5.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Critical,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440007"),
                Metric = "vibration",
                Threshold = 3.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Warning,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440009"),
                Metric = "power_consumption",
                Threshold = 1000.0,
                Comparison = RuleEntity.ERuleComparison.GreaterThan,
                Severity = RuleEntity.EAlertSeverity.Warning,
                Enabled = true
            },
            new()
            {
                DeviceId = Guid.Parse("550e8400-e29b-41d4-a716-446655440009"),
                Metric = "power_factor",
                Threshold = 0.85,
                Comparison = RuleEntity.ERuleComparison.LessThan,
                Severity = RuleEntity.EAlertSeverity.Warning,
                Enabled = true
            }
        };

        await context.Rules.AddRangeAsync(rules);
        await context.SaveChangesAsync();

        logger.LogInformation("SQL Server data seeded successfully: {DeviceCount} devices and {RuleCount} rules", 
            devices.Count, rules.Count);
    }

    private static async Task InitializeCassandraSchemaAsync(IServiceProvider serviceProvider, ILogger logger)
    {
        logger.LogInformation("Initializing Cassandra schema...");

        var cluster = serviceProvider.GetRequiredService<ICluster>();
        using var systemSession = cluster.Connect();
        var keyspaceQuery = "SELECT keyspace_name FROM system_schema.keyspaces WHERE keyspace_name = 'iocmonitor'";
        var keyspaceResult = await systemSession.ExecuteAsync(new SimpleStatement(keyspaceQuery));
        
        if (!keyspaceResult.Any())
        {
            logger.LogInformation("Creating Cassandra keyspace...");
            
            var createKeyspace = @"
                CREATE KEYSPACE IF NOT EXISTS iocmonitor
                WITH replication = {'class': 'SimpleStrategy', 'replication_factor': 1}";
            
            await systemSession.ExecuteAsync(new SimpleStatement(createKeyspace));
            logger.LogInformation("Cassandra keyspace 'iocmonitor' created successfully");
        }
        
        using var session = cluster.Connect("iocmonitor");
        var tableQuery = "SELECT table_name FROM system_schema.tables WHERE keyspace_name = 'iocmonitor' AND table_name = 'telemetry_raw'";
        var tableResult = await session.ExecuteAsync(new SimpleStatement(tableQuery));
        
        if (!tableResult.Any())
        {
            logger.LogInformation("Creating Cassandra tables...");

            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE TABLE IF NOT EXISTS iocmonitor.telemetry_raw (
                    device_id text,
                    timestamp timestamp,
                    metric text,
                    value double,
                    location text,
                    metadata map<text, text>,
                    PRIMARY KEY ((device_id, metric), timestamp)
                ) WITH CLUSTERING ORDER BY (timestamp DESC)
                AND compaction = {'class': 'TimeWindowCompactionStrategy', 'compaction_window_size': 1, 'compaction_window_unit': 'DAYS'}
                AND default_time_to_live = 2592000"));

            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE TABLE IF NOT EXISTS iocmonitor.historical_aggregates (
                    device_id text,
                    metric text,
                    bucket timestamp,
                    avg double,
                    min double,
                    max double,
                    count bigint,
                    PRIMARY KEY ((device_id, metric), bucket)
                ) WITH CLUSTERING ORDER BY (bucket DESC)"));

            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE TABLE IF NOT EXISTS iocmonitor.alerts (
                    alert_id uuid,
                    device_id text,
                    metric text,
                    triggered_at timestamp,
                    value double,
                    severity text,
                    rule_id uuid,
                    PRIMARY KEY (alert_id)
                )"));

            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE TABLE IF NOT EXISTS iocmonitor.alerts_by_device (
                    device_id text,
                    triggered_at timestamp,
                    alert_id uuid,
                    metric text,
                    value double,
                    severity text,
                    PRIMARY KEY ((device_id), triggered_at, alert_id)
                ) WITH CLUSTERING ORDER BY (triggered_at DESC)"));

            logger.LogInformation("Cassandra tables created successfully: telemetry_raw, historical_aggregates, alerts, alerts_by_device");
        }
        else
        {
            logger.LogInformation("Cassandra tables already exist, skipping creation");
        }

        logger.LogInformation("Cassandra schema initialized successfully");
    }
}
