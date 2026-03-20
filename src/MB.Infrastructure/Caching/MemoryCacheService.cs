using MB.Application.Cache;
using MB.Application.Features.Movies.DTO;
using MB.Application.Features.Movies.Requests;
using MB.Application.Interfaces.Caching;
using MB.Application.Logging;
using MB.Application.Options;
using MB.Domain.Common;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MB.Infrastructure.Caching;

public sealed class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    IOptions<CachingOptions> _cachingOptions;
    ILogger<MemoryCacheService> _logger;

    public MemoryCacheService(IMemoryCache cache, IOptions<CachingOptions> cachingOptions, ILogger<MemoryCacheService> logger)
    {
        _cache = cache;
        _cachingOptions = cachingOptions;
        _logger = logger;
    }

    private bool TryGetValue<T>(CacheKey key, out T? value) =>
        _cache.TryGetValue(key.Value, out value);


    public Task SetMovieCacheAsync(MovieDetailsRequest request, Result<CacheKey> cacheKeyResult, MovieDetailsDto movieDto)
    {
        var ttl = TimeSpan.FromSeconds(_cachingOptions.Value.TtlSeconds);
        _cache.Set(cacheKeyResult.Value, movieDto, ttl);
        _logger.Debug<MemoryCacheService>(nameof(SetMovieCacheAsync), "Cached movie {MovieId} ttlSeconds={Ttl}", request.MovieId, _cachingOptions.Value.TtlSeconds);

        return Task.CompletedTask;
    }
    public void SetCache<T>(CacheKey key, T value, object? identifier = null)
    {
        var ttl = TimeSpan.FromSeconds(_cachingOptions.Value.TtlSeconds);
        _cache.Set(key, value, ttl);

        _logger.Debug<MemoryCacheService>(nameof(SetCache), "Cached {Type} {Identifier} ttlSeconds={Ttl}", typeof(T).Name, identifier, ttl.TotalSeconds);
    }

    public bool TryGetFromCache<TId, TValue>(Result<CacheKey> cacheKeyResult, TId id, out TValue? cached)
    {
        cached = default;

        if (!cacheKeyResult.IsSuccess)
        {
            _logger.Debug<MemoryCacheService>(nameof(TryGetFromCache), "Invalid cache key for {Type} {Id}", typeof(TValue).Name, id);
            return false;
        }

        if (TryGetValue(cacheKeyResult.Value, out cached) && cached is not null)
        {
            _logger.Debug<MemoryCacheService>(nameof(TryGetFromCache), "Cache hit for {Type} {Id}", typeof(TValue).Name, id);
            return true;
        }

        _logger.Debug<MemoryCacheService>(nameof(TryGetFromCache), "Cache miss for {Type} {Id}", typeof(TValue).Name, id);
        return false;
    }

}
