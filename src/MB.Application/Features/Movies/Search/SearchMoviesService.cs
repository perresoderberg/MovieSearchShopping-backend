using MB.Application.Features.Movies.Common;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies.Search;

public sealed class SearchMoviesService : IMovieSearchService
{
    private readonly IMovieExternalClient _client;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<SearchMoviesService> _logger;

    public SearchMoviesService(IMovieExternalClient client, IApplicationDbContext context, ILogger<SearchMoviesService> logger)
    {
        _client = client;
        _context = context;
        _logger = logger;
    }

    public async Task<Result<SearchMoviesResponse>> SearchAsync(SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<SearchMoviesService>(nameof(SearchAsync), "Start {@Request}", request);

        if (request.Title.HasValue())
        {
            return await SearchByNameAsync(request, cancellationToken);
        }

        return await SearchByFiltersAsync(request, cancellationToken);
    }

    private async Task<Result<SearchMoviesResponse>> SearchByNameAsync(SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        var titleResult = MovieTitle.Create(request.Title);
        if (titleResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(titleResult.Error);
        }

        // Check database first
        var searchTitle = titleResult.Value!.Value;
        var dbMovies = await _context.Movies
            .Where(m => EF.Functions.Like(m.Title.Value, $"%{searchTitle}%"))
            .ToListAsync(cancellationToken);

        if (dbMovies.Count > 0)
        {
            _logger.Info<SearchMoviesService>(nameof(SearchByNameAsync), "Found {Count} movies in DB for {Title}", dbMovies.Count, request.Title);
            List<MovieDetailsDto> dbMovieDtos = [.. dbMovies.Select(m => MovieDetailsMapper.ToDto(m))];
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(dbMovieDtos));
        }

        // Not in DB, fetch from external API
        _logger.Info<SearchMoviesService>(nameof(SearchByNameAsync), "No movies found in DB for {Title}, fetching from external API", request.Title);
        var query = new SearchByNameQuery(titleResult.Value!, request.Year);
        var moviesResult = await _client.FindMoviesByNameAsync(query, cancellationToken);
        if (moviesResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(moviesResult.Error);
        }

        var movies = moviesResult.Value ?? Array.Empty<MB.Domain.Entities.Movie>();
        if (movies.Count == 0)
        {
            _logger.Info<SearchMoviesService>(nameof(SearchByNameAsync), "Searching for {Title} - No movies found", request.Title);
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(Array.Empty<MovieDetailsDto>()));
        }

        // Save to database (only movies that don't exist)
        foreach (var movie in movies)
        {
            // Extract value before query to avoid closure issues with owned entities
            var movieTitleValue = movie.Title.Value;
            
            var existingMovie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Title.Value == movieTitleValue, cancellationToken);
            
            if (existingMovie == null)
            {
                _context.Movies.Add(movie);
                _logger.Debug<SearchMoviesService>(nameof(SearchByNameAsync), "Adding movie {Title} ({Id}) to database", movie.Title.Value, movie.Id.Value);
            }
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        _logger.Info<SearchMoviesService>(nameof(SearchByNameAsync), "Saved {Count} new movies to database", movies.Count);

        // Map to DTOs
        List<MovieDetailsDto> movieDtos = [.. movies.Select(m => MovieDetailsMapper.ToDto(m))];

        _logger.Info<SearchMoviesService>(nameof(SearchByNameAsync), "Found {Count} movies for {Title}", movieDtos.Count, request.Title);
        return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(movieDtos));
    }

    private async Task<Result<SearchMoviesResponse>> SearchByFiltersAsync(SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        var filterQuery = new SearchByFiltersQuery(
            request.ReleaseDateGte,
            request.ReleaseDateLte,
            request.VoteAverageGte,
            request.VoteAverageLte,
            request.VoteCountGte,
            request.VoteCountLte,
            request.WithCast ?? Array.Empty<int>(),
            request.WithGenres ?? Array.Empty<MovieGenreEnum>());

        _logger.Debug<SearchMoviesService>(nameof(SearchByFiltersAsync), "Filter query {@Query}", filterQuery);

        var moviesResult = await _client.FindMoviesByFiltersAsync(filterQuery, cancellationToken);
        if (moviesResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(moviesResult.Error);
        }

        var movies = moviesResult.Value ?? Array.Empty<MB.Domain.Entities.Movie>();
        if (movies.Count == 0)
        {
            _logger.Info<SearchMoviesService>(nameof(SearchByFiltersAsync), "No movies found for filters");
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(Array.Empty<MovieDetailsDto>()));
        }

        // Map to DTOs
        List<MovieDetailsDto> movieDtos = [.. movies.Select(m => MovieDetailsMapper.ToDto(m))];

        _logger.Info<SearchMoviesService>(nameof(SearchByFiltersAsync), "Found {Count} movies for filters", movieDtos.Count);
        return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(movieDtos));
    }
}
