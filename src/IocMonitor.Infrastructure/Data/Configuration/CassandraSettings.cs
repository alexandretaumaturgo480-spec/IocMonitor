namespace IocMonitor.Infrastructure.Data.Configuration;

public class CassandraSettings
{
    public string[] ContactPoints { get; set; } = { "localhost" };
    public int Port { get; set; } = 9042;
    public string Keyspace { get; set; } = "iocmonitor";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int ConnectionTimeout { get; set; } = 5000;
    public string LocalDatacenter { get; set; } = "datacenter1";
    public int ReplicationFactor { get; set; } = 3;
}