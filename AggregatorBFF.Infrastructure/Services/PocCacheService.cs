using System.Threading.Tasks;

using AggregatorBFF.Application.Interfaces;

using Microsoft.Extensions.Caching.Memory;

namespace AggregatorBFF.Infrastructure.Services;

/// <summary>
/// POC Implementation of Cache Service using IMemoryCache.
/// Production Implementation would use Redis (IDistributedCache).
/// Author: Tapan Mishra
/// </summary>
public class PocCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public PocCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<T?> GetAsync<T>(string key)
    {
        return Task.FromResult(_cache.Get<T>(key));
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiration = null)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpiration ?? TimeSpan.FromMinutes(5)
        };
        _cache.Set(key, value, options);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
}
