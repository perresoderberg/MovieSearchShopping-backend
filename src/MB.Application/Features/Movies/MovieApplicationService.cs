using MB.Application.Cache;
using MB.Application.Features.Movies.Commands;
using MB.Application.Features.Movies.DTO;
using MB.Application.Features.Movies.Requests;
using MB.Application.Features.Movies.Response;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Application.Utilities;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies;

public sealed class MovieApplicationService : IMovieApplicationService
{
    private readonly IApplicationDbContext _dbContext;

    private readonly IMovieReadRepository _movieReadRepository;
    private readonly IMovieWriteRepository _movieWriteRepository;
    private readonly IMovieCommandService _movieCommandService;
    private readonly ICacheService _cache;
    private readonly ILogger<MovieApplicationService> _logger;

    public MovieApplicationService(

        IMovieReadRepository movieReadRepository,
        IMovieWriteRepository movieWriteRepository,
        IMovieCommandService commandService,
        ICacheService cache,
        ILogger<MovieApplicationService> logger,
        IApplicationDbContext dbContext)
    {
        _movieReadRepository = movieReadRepository;
        _movieWriteRepository = movieWriteRepository;
        _movieCommandService = commandService;
        _cache = cache;
        _logger = logger;
        _dbContext = dbContext;
    }

    public async Task<Result<MovieDetailsResponse>> HandleGetMovieDetailsAsync(MovieDetailsRequest request, CancellationToken ct)
    {
        var movieIdResult = MovieId.Create(request.MovieId);

        if (movieIdResult.IsFailure)
            return Result<MovieDetailsResponse>.Fail(movieIdResult.Error);

        var movieId = movieIdResult.Value!;


        var cacheKeyResult = CacheKey.Create($"movie-details:{movieId.Value}");
        if (_cache.TryGetFromCache(cacheKeyResult, movieId, out MovieDetailsDto? cached))
        {
            return Result<MovieDetailsResponse>.Ok(new MovieDetailsResponse(cached));
        }

        var movieDto = await _movieReadRepository.GetDetailsAsync(movieId, ct);

        if (movieDto == null)
        {
            var syncResult = await _movieCommandService.SyncMovieDetailsAsync(movieId, ct);

            if (syncResult.IsFailure)
                return Result<MovieDetailsResponse>.Fail(syncResult.Error);

            movieDto = await _movieReadRepository.GetDetailsAsync(movieId, ct);

            if (movieDto == null)
                return Result<MovieDetailsResponse>.Fail(
                    ErrorCodes.NotFound,
                    $"Movie {movieId.Value} not found");
        }

        if (cacheKeyResult.IsSuccess)
            _cache.SetCache(cacheKeyResult.Value, movieDto, movieDto.Id);

        _logger.Info<MovieQueryService>(nameof(HandleGetMovieDetailsAsync), "Done MovieId={MovieId}", movieDto.Id);

        return Result<MovieDetailsResponse>.Ok(new MovieDetailsResponse(movieDto));

    }
    public async Task<Result<string>> UpdateAsync(UpdateMovieCommand command, CancellationToken ct)
    {
        if (command.ETag == null)
            return Result<string>.Fail(
                ErrorCodes.PreconditionRequired,
                "If-Match header required");

        var movieIdResult = MovieId.Create(command.MovieId);

        if (movieIdResult.IsFailure)
            return Result<string>.Fail(movieIdResult.Error);

        var movie = await _movieReadRepository.GetByIdAsync(movieIdResult.Value!, ct);

        if (movie == null)
            return Result<string>.Fail(ErrorCodes.NotFound, "Movie not found");

        var updateResult = movie.UpdateEditableFields(
            command.Request.Title,
            command.Request.Overview,
            command.Request.ReleaseDate,
            command.Request.Runtime,
            command.Request.Tagline,
            command.Request.VoteAverage,
            command.Request.VoteCount,
            command.Request.Popularity,
            command.Request.Budget,
            command.Request.Revenue);

        if (updateResult.IsFailure)
            return Result<string>.Fail(updateResult.Error);

        var clientVersion = ETagHelper.FromETag(command.ETag);

        try
        {
            await _movieWriteRepository.UpdateAsync(movie, clientVersion, ct);
            await _dbContext.SaveChangesAsync(ct);

        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<string>.Fail(
                ErrorCodes.ConcurrencyConflict,
                "Movie updated by another user");
        }

        return Result<string>.Ok(
            ETagHelper.ToETag(movie.RowVersion));
    }
}
