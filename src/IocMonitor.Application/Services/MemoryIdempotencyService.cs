using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Application.Services;

public class MemoryIdempotencyService : IIdempotencyService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<MemoryIdempotencyService> _logger;
    private readonly TimeSpan _defaultTtl = TimeSpan.FromMinutes(30);
    
    private const string PREFIX = "idempotency:";

    public MemoryIdempotencyService(
        IMemoryCache cache,
        ILogger<MemoryIdempotencyService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public Task<bool> IsProcessedAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var key = GetCacheKey(idempotencyKey);
            var isProcessed = _cache.TryGetValue(key, out _);
            
            _logger.LogDebug("Idempotency check for key {IdempotencyKey}: {IsProcessed}", 
                idempotencyKey, isProcessed);
            
            return Task.FromResult(isProcessed);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking idempotency for key {IdempotencyKey}", idempotencyKey);
            return Task.FromResult(false);
        }
    }

    public Task MarkAsProcessedAsync(string idempotencyKey, object? result = null, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var key = GetCacheKey(idempotencyKey);
            var expiration = ttl ?? _defaultTtl;
            
            var cacheEntry = new IdempotencyCacheEntry
            {
                ProcessedAt = DateTime.UtcNow,
                Result = result
            };

            _cache.Set(key, cacheEntry, expiration);
            
            _logger.LogDebug("Marked as processed: {IdempotencyKey} with TTL {Ttl}", 
                idempotencyKey, expiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking as processed for key {IdempotencyKey}", idempotencyKey);
        }
        
        return Task.CompletedTask;
    }

    public Task<T?> GetProcessedResultAsync<T>(string idempotencyKey, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var key = GetCacheKey(idempotencyKey);
            
            if (_cache.TryGetValue(key, out IdempotencyCacheEntry? cacheEntry) && cacheEntry?.Result != null)
            {
                if(cacheEntry == null)
                {
                    return Task.FromResult<T?>(null);
                }
                if (cacheEntry.Result is T result)
                {
                    return Task.FromResult<T?>(result);
                }
                
                return Task.FromResult<T?>(null);
            }

            return Task.FromResult<T?>(null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting processed result for key {IdempotencyKey}", idempotencyKey);
            return Task.FromResult<T?>(null);
        }
    }

    public Task RemoveAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var key = GetCacheKey(idempotencyKey);
            _cache.Remove(key);
            
            _logger.LogDebug("Removed idempotency key: {IdempotencyKey}", idempotencyKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing idempotency key {IdempotencyKey}", idempotencyKey);
        }
        
        return Task.CompletedTask;
    }

    private static string GetCacheKey(string idempotencyKey) => $"{PREFIX}{idempotencyKey}";

    private class IdempotencyCacheEntry
    {
        public DateTime ProcessedAt { get; set; }
        public object? Result { get; set; }
    }
}