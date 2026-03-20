using MB.Application.External;
using MB.Application.Features.Movies.DTO;
using MB.Application.Features.Movies.Mappers;
using MB.Application.Features.Movies.Requests;
using MB.Application.Features.Movies.Response;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies;

public class MovieQueryService : IMovieQueryService
{
    private readonly IExternalClient _client;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<MovieQueryService> _logger;
    private readonly IMovieWriteRepository _movieWriteRepository;
    private readonly IMovieReadRepository _movieReadRepository;
    private readonly IMovieReviewRepository _movieReviewRepository;
    private readonly ICacheService _cacheService;
    private readonly IMovieCommandService _movieCommandService;
    public MovieQueryService(IExternalClient client, IApplicationDbContext context, ILogger<MovieQueryService> logger, IMovieWriteRepository movieWriteRepository,
        IMovieReadRepository movieReadRepository, ICacheService cacheService, IMovieCommandService movieCommandService, IMovieReviewRepository movieReviewRepository)
    {
        _client = client;
        _context = context;
        _logger = logger;
        _cacheService = cacheService;
        _movieCommandService = movieCommandService;
        _movieReviewRepository = movieReviewRepository;
        _movieWriteRepository = movieWriteRepository;
        _movieReadRepository = movieReadRepository;
    }


    public async Task<Result<SearchMoviesResponse>> SearchAsync(SearchMoviesRequest request, CancellationToken ct)
    {
        _logger.Info<MovieQueryService>(nameof(SearchAsync), "Start {@Request}", request);

        if (request.Title.HasValue())
        {
            return await SearchByNameAsync(request, ct);
        }

        return await SearchByFiltersAsync(request, ct);
    }
    private static bool IsTransient(SqlException ex) => ex.Number == -2; // Timeout
    private async Task<Result<SearchMoviesResponse>> SearchByNameAsync(SearchMoviesRequest request, CancellationToken ct)
    {
        var titleResult = MovieTitle.Create(request.Title);
        if (titleResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(titleResult.Error);
        }
        var searchTitle = titleResult.Value!.Value;

        List<Movie> dbMovies = await _context.Movies
        .Where(m => EF.Functions.Like(m.Title.Value, $"%{searchTitle}%"))
        .ToListAsync(ct);

        if (dbMovies is { } && dbMovies.Count > 0)
        {
            _logger.Info<MovieQueryService>(nameof(SearchByNameAsync), "Found {Count} movies in DB for {Title}", dbMovies.Count, request.Title);
            List<MovieDetailsDto> dbMovieDtos = [.. dbMovies.Select(m => MovieDetailsMapper.ToDto(m))];
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(dbMovieDtos));
        }

        _logger.Info<MovieQueryService>(nameof(SearchByNameAsync), "No movies found in DB for {Title}, fetching from external API", request.Title);
        var query = new SearchByNameQuery(titleResult.Value!, request.Year);
        var moviesResult = await _client.FindMoviesByNameAsync(query, ct);
        if (moviesResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(moviesResult.Error);
        }

        var movies = moviesResult.Value ?? Array.Empty<Movie>();
        if (movies.Count == 0)
        {
            _logger.Info<MovieQueryService>(nameof(SearchByNameAsync), "Searching for {Title} - No movies found", request.Title);
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(Array.Empty<MovieDetailsDto>()));
        }

        _logger.Info<MovieQueryService>(nameof(SearchByNameAsync), "Saved {Count} new movies to database", movies.Count);

        // Map to DTOs
        List<MovieDetailsDto> movieDtos = [.. movies.Select(m => MovieDetailsMapper.ToDto(m))];

        _logger.Info<MovieQueryService>(nameof(SearchByNameAsync), "Found {Count} movies for {Title}", movieDtos.Count, request.Title);
        return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(movieDtos));
    }

    private async Task<Result<SearchMoviesResponse>> SearchByFiltersAsync(SearchMoviesRequest request, CancellationToken ct)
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

        _logger.Debug<MovieQueryService>(nameof(SearchByFiltersAsync), "Filter query {@Query}", filterQuery);

        var moviesResult = await _client.FindMoviesByFiltersAsync(filterQuery, ct);
        if (moviesResult.IsFailure)
        {
            return Result<SearchMoviesResponse>.Fail(moviesResult.Error);
        }

        var movies = moviesResult.Value ?? Array.Empty<Movie>();
        if (movies.Count == 0)
        {
            _logger.Info<MovieQueryService>(nameof(SearchByFiltersAsync), "No movies found for filters");
            return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(Array.Empty<MovieDetailsDto>()));
        }

        List<MovieDetailsDto> movieDtos = [.. movies.Select(m => MovieDetailsMapper.ToDto(m))];

        _logger.Info<MovieQueryService>(nameof(SearchByFiltersAsync), "Found {Count} movies for filters", movieDtos.Count);
        return Result<SearchMoviesResponse>.Ok(new SearchMoviesResponse(movieDtos));
    }
    public async Task<Result<GetAllMoviesResponse>> GetAllAsync(GetAllMoviesRequest request, CancellationToken ct)
    {

        _logger.Info<MovieQueryService>(nameof(GetAllAsync), "Start PageNumber={PageNumber} PageSize={PageSize}", request.PageNumber, request.PageSize);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = request.PageSize;

        var query = _context.Movies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(m => m.Title.Value.ToLower().Contains(search));
        }

        var sortBy = (request.SortBy ?? "Title").Trim();
        var isDesc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = (sortBy.ToLowerInvariant(), isDesc) switch
        {
            ("id", true) => query.OrderByDescending(m => m.Id.Value),
            ("id", false) => query.OrderBy(m => m.Id.Value),
            ("releasedate" or "release_date", true) => query.OrderByDescending(m => m.ReleaseDate != null ? m.ReleaseDate.Value : default),
            ("releasedate" or "release_date", false) => query.OrderBy(m => m.ReleaseDate != null ? m.ReleaseDate.Value : default),
            ("popularity", true) => query.OrderByDescending(m => m.Popularity != null ? m.Popularity.Value : (double?)null),
            ("popularity", false) => query.OrderBy(m => m.Popularity != null ? m.Popularity.Value : (double?)null),
            ("voteaverage" or "vote_average", true) => query.OrderByDescending(m => m.VoteAverage != null ? m.VoteAverage.Value : (decimal?)null),
            ("voteaverage" or "vote_average", false) => query.OrderBy(m => m.VoteAverage != null ? m.VoteAverage.Value : (decimal?)null),
            (_, true) => query.OrderByDescending(m => m.Title.Value),
            (_, false) => query.OrderBy(m => m.Title.Value),
        };

        var totalCount = await query.CountAsync(ct);

        var movies = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = movies.Select(m => MovieDetailsMapper.ToDto(m)).ToList();

        var maxPage = (int)Math.Ceiling(totalCount / (double)pageSize);
        var response = new GetAllMoviesResponse(dtos, totalCount, maxPage);

        _logger.Info<MovieQueryService>(nameof(GetAllAsync), "Done Returned={Count}", dtos.Count);

        return Result<GetAllMoviesResponse>.Ok(response);
    }

    public async Task<Result<MovieCreditResponse>> GetCreditAsync(MovieCastRequest request, CancellationToken tc)
    {
        _logger.Info<MovieQueryService>(nameof(GetCreditAsync), "Start MovieId={MovieId}", request.MovieId);

        var idResult = MovieId.Create(request.MovieId);

        if (idResult.IsFailure)
        {
            _logger.Debug<MovieQueryService>(nameof(GetCreditAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);

            return Result<MovieCreditResponse>.Fail(idResult.Error);
        }

        var movieId = idResult.Value!;

        var result = await _client.GetMovieCreditAsync(movieId, tc);

        if (result.IsFailure)
        {
            _logger.Debug<MovieQueryService>(nameof(GetCreditAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);

            return Result<MovieCreditResponse>.Fail(result.Error);
        }

        var credits = result.Value!.ToList();

        try
        {
            await _movieCommandService.SyncCreditsAsync(movieId, credits, tc);
        }
        catch (Exception ex)
        {

            throw;
        }

        List<MovieCreditDto> creditDtos =
            [.. credits.Select(MovieCreditMapper.ToDto)];

        //creditDtos = creditDtos.Where(c => c.Department != DepartmentType.None).ToList();
        creditDtos = creditDtos.Where(c => c.Department == DepartmentType.Acting).ToList();

        _logger.Info<MovieQueryService>(nameof(GetCreditAsync), "Done TotalCastCount={Count}", creditDtos.Count);

        return Result<MovieCreditResponse>.Ok(new MovieCreditResponse(creditDtos));
    }
    public async Task<Result<MovieReviewsResponse>> GetReviewsAsync(MovieReviewsRequest request, CancellationToken ct)
    {

        _logger.Info<MovieQueryService>(nameof(GetReviewsAsync), "Start MovieId={MovieId}", request.MovieId);

        var idResult = MovieId.Create(request.MovieId);
        if (idResult.IsFailure)
        {
            _logger.Debug<MovieQueryService>(nameof(GetReviewsAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<MovieReviewsResponse>.Fail(idResult.Error);
        }

        if (await _movieReviewRepository.ExistsForMovie(idResult.Value!, ct))
        {
            _logger.Debug<MovieQueryService>(nameof(GetReviewsAsync), "Reviews already stored for movie {MovieId}", request.MovieId);

            return Result<MovieReviewsResponse>.Ok(
                new MovieReviewsResponse(Array.Empty<MovieReviewDto>())
            );
        }

        var result = await _client.GetMovieReviewsAsync(idResult.Value!, ct);
        if (result.IsFailure)
        {
            _logger.Debug<MovieQueryService>(nameof(GetReviewsAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<MovieReviewsResponse>.Fail(result.Error);
        }

        var reviews = result.Value!.Take(Constants.NUMBER_OF_REVIEWS_PER_MOVIE).ToList();

        foreach (var review in reviews)
        {
            await _movieReviewRepository.UpsertReviewAsync(review, ct);
        }

        await _context.SaveChangesAsync(ct);

        List<MovieReviewDto> movieReviews = [.. result.Value!.Select(MovieReviewMapper.ToDto)];
        _logger.Info<MovieQueryService>(nameof(GetReviewsAsync), "Done reviewsCount={Count}", reviews.Count);
        return Result<MovieReviewsResponse>.Ok(new MovieReviewsResponse(movieReviews));
    }

}