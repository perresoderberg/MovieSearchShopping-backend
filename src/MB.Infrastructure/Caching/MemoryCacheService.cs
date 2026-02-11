using MB.Application.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace MB.Infrastructure.Caching;

public sealed class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public bool TryGetValue<T>(CacheKey key, out T? value) =>
        _cache.TryGetValue(key.Value, out value);

    public void Set<T>(CacheKey key, T value, TimeSpan ttl) =>
        _cache.Set(key.Value, value, ttl);
}
