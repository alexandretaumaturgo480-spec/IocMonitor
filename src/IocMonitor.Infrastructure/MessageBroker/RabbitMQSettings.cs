namespace IocMonitor.Infrastructure.MessageBroker;

public class RabbitMQSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string VirtualHost { get; set; } = "/";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string ConnectionString { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = false;
    public int RetryCount { get; set; } = 3;
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(5);
    public int ConcurrentMessageLimit { get; set; } = 10;
    public int PrefetchCount { get; set; } = 50;
}