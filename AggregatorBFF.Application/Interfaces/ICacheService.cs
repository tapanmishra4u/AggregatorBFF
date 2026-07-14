using System.Threading.Tasks;

namespace AggregatorBFF.Application.Interfaces;

/// <summary>
/// Distributed Cache Abstraction for High-Performance Scalability.
/// Author: Tapan Mishra
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? absoluteExpiration = null);
    Task RemoveAsync(string key);
}
