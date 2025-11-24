namespace IocMonitor.Application.Services;

public interface IIdempotencyService
{
    Task<bool> IsProcessedAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task MarkAsProcessedAsync(string idempotencyKey, object? result = null, TimeSpan? ttl = null, CancellationToken cancellationToken = default);

    Task<T?> GetProcessedResultAsync<T>(string idempotencyKey, CancellationToken cancellationToken = default) where T : class;

    Task RemoveAsync(string idempotencyKey, CancellationToken cancellationToken = default);
}

public class IdempotencyResult<T>
{
    public bool WasProcessed { get; init; }
    public T? Result { get; init; }
    public DateTime ProcessedAt { get; init; }
}