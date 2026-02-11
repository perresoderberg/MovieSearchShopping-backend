using MB.Application.Features.Movies.Common;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Application.Options;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MB.Application.Features.Movies.Details;

public sealed class MovieDetailsService : IMovieDetailsService
{
    private readonly IMovieExternalClient _client;
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cache;
    private readonly IOptions<CachingOptions> _cachingOptions;
    private readonly ILogger<MovieDetailsService> _logger;

    public MovieDetailsService(
        IMovieExternalClient client,
        IApplicationDbContext context,
        ICacheService cache,
        IOptions<CachingOptions> cachingOptions,
        ILogger<MovieDetailsService> logger)
    {
        _client = client;
        _context = context;
        _cache = cache;
        _cachingOptions = cachingOptions;
        _logger = logger;
    }

    public async Task<Result<MovieDetailsResponse>> GetDetailsAsync(MovieDetailsRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MovieDetailsService>(nameof(GetDetailsAsync), "Start MovieId={MovieId}", request.MovieId);

        var idResult = MovieId.Create(request.MovieId);
        if (idResult.IsFailure)
        {
            return Result<MovieDetailsResponse>.Fail(idResult.Error);
        }

        var cacheKeyResult = CacheKey.Create($"movie-details:{idResult.Value!.Value}");
        if (cacheKeyResult.IsSuccess && _cache.TryGetValue(cacheKeyResult.Value, out MovieDetailsDto? cached) && cached is not null)
        {
            _logger.Debug<MovieDetailsService>(nameof(GetDetailsAsync), "Found movie {MovieId} in cache - return", request.MovieId);
            return Result<MovieDetailsResponse>.Ok(new MovieDetailsResponse(cached));
        }

        _logger.Debug<MovieDetailsService>(nameof(GetDetailsAsync), "Did not find movie {MovieId} in cache - call TMDB", request.MovieId);
        var apiResult = await _client.GetMovieDetailsAsync(idResult.Value!, cancellationToken);
        if (apiResult.IsFailure)
        {
            return Result<MovieDetailsResponse>.Fail(apiResult.Error);
        }

        var api = apiResult.Value!;

        // Upsert Movie
        var existingMovie = await _context.Movies.FindAsync([(object)idResult.Value!], cancellationToken);
        if (existingMovie is not null)
        {
            existingMovie.UpdateFrom(api.Movie);
        }
        else
        {
            _context.Movies.Add(api.Movie);
        }

        // Upsert MovieGenres: for each TMDB genre id (MovieGenreId), link to our Genre and add MovieGenreLink
        var existingGenreIds = await _context.MovieGenreLinks
            .Where(mg => mg.MovieId == idResult.Value!)
            .Select(mg => mg.GenreId)
            .ToListAsync(cancellationToken);

        var genresByMovieGenreId = await _context.Genres
            .Where(g => api.GenreIds.Contains(g.MovieGenreId))
            .ToDictionaryAsync(g => g.MovieGenreId, cancellationToken);
        // Create connection row Movie -> Genre. Table MovieGenre.
        foreach (var tmdbGenreId in api.GenreIds)
        {
            if (!genresByMovieGenreId.TryGetValue(tmdbGenreId, out var genre))
                continue;
            if (existingGenreIds.Contains(genre.Id))
                continue;
            var linkResult = MovieGenreLink.Create(idResult.Value!, genre.Id);
            if (linkResult.IsSuccess)
                _context.MovieGenreLinks.Add(linkResult.Value!);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Load movie and genres for DTO
        var movie = await _context.Movies
            .AsNoTracking()
            .FirstAsync(m => m.Id == idResult.Value!, cancellationToken);

        var genreIds = await _context.MovieGenreLinks
            .Where(mg => mg.MovieId == idResult.Value!)
            .Select(mg => mg.GenreId)
            .ToListAsync(cancellationToken);

        var genreDtos = genreIds.Count == 0
            ? (IReadOnlyList<MovieGenreDto>)[]
            : await _context.Genres
                .Where(g => genreIds.Contains(g.Id))
                .Select(g => new MovieGenreDto(g.MovieGenreId, g.Name))
                .ToListAsync(cancellationToken);

        var dto = MovieDetailsMapper.ToDto(movie, genreDtos);

        if (cacheKeyResult.IsSuccess)
        {
            var ttl = TimeSpan.FromSeconds(_cachingOptions.Value.MovieDetailsTtlSeconds);
            _cache.Set(cacheKeyResult.Value, dto, ttl);
            _logger.Debug<MovieDetailsService>(nameof(GetDetailsAsync), "Cached movie {MovieId} ttlSeconds={Ttl}", request.MovieId, _cachingOptions.Value.MovieDetailsTtlSeconds);
        }

        _logger.Info<MovieDetailsService>(nameof(GetDetailsAsync), "Done MovieId={MovieId}", request.MovieId);
        return Result<MovieDetailsResponse>.Ok(new MovieDetailsResponse(dto));
    }
}
