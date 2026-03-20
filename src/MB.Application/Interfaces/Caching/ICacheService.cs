using MB.Application.Cache;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Caching;

public interface ICacheService
{
    //Task<bool> GetMovieCacheAsync(Result<CacheKey> cacheKeyResult, MovieId movieId, out MovieDetailsDto? cached);
    //Task SetMovieCacheAsync(MovieDetailsRequest request, Result<CacheKey> cacheKeyResult, MovieDetailsDto movieDto);
    //Task<bool> GetPersonCacheAsync(Result<CacheKey> cacheKeyResult, PersonId personId, out PersonDetailsDto? cached);
    bool TryGetFromCache<TId, TValue>(Result<CacheKey> cacheKeyResult, TId id, out TValue? cached);
    void SetCache<T>(CacheKey key, T value, object? identifier = null);
}
