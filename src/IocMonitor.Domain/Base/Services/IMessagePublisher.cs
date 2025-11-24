namespace IocMonitor.Domain.Base.Services;

public interface IMessagePublisher
{
    Task PublishAsync<T>(T message, string topic, CancellationToken cancellationToken = default) where T : class;
    Task PublishAsync<T>(T message, string topic, string routingKey, CancellationToken cancellationToken = default) where T : class;
    Task PublishAsync<T>(T message, MessageOptions options, CancellationToken cancellationToken = default) where T : class;
}

public class MessageOptions
{
    public string Topic { get; set; } = string.Empty;
    public string RoutingKey { get; set; } = string.Empty;
    public Dictionary<string, object> Headers { get; set; } = new();
    public TimeSpan? Delay { get; set; }
    public int RetryCount { get; set; } = 0;
    public bool Persistent { get; set; } = true;
    public int Priority { get; set; } = 0;
    public TimeSpan? TimeToLive { get; set; }
}