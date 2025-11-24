namespace IocMonitor.Infrastructure.Data.Configuration;

public class DatabaseSettings
{
    public SqlServerSettings SqlServer { get; set; } = new();
    public CassandraSettings Cassandra { get; set; } = new();
}