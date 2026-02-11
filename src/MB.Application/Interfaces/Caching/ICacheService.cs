namespace MB.Application.Interfaces.Caching;

public interface ICacheService
{
    bool TryGetValue<T>(CacheKey key, out T? value);
    void Set<T>(CacheKey key, T value, TimeSpan ttl);
}
