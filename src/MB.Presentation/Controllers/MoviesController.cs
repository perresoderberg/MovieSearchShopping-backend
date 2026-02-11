using Asp.Versioning;
using MB.Application.Features.Movies.Cast;
using MB.Application.Features.Movies.Details;
using MB.Application.Features.Movies.List;
using MB.Application.Features.Movies.Reviews;
using MB.Application.Features.Movies.Search;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/movies")]
public sealed class MoviesController : ApiControllerBase
{
    private readonly IMovieSearchService _searchService;
    private readonly IMovieDetailsService _detailsService;
    private readonly IMovieCastService _castService;
    private readonly IMovieReviewsService _reviewsService;
    private readonly IMoviesListService _listService;
    private readonly ILogger<MoviesController> _logger;
    private readonly TelemetryClient _telemetry;

    public MoviesController(
        IMovieSearchService searchService,
        IMovieDetailsService detailsService,
        IMovieCastService castService,
        IMovieReviewsService reviewsService,
        IMoviesListService listService,
        ILogger<MoviesController> logger,
        TelemetryClient telemetry)
    {
        _searchService = searchService;
        _detailsService = detailsService;
        _castService = castService;
        _reviewsService = reviewsService;
        _listService = listService;
        _logger = logger;
        _telemetry = telemetry;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetAll), "Request {@Request}", request);
        var result = await _listService.GetAllAsync(request, cancellationToken);
        _logger.Info<MoviesController>(nameof(GetAll), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchMovies([FromBody] SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(SearchMovies), "Request {@Request}", request);
        var result = await _searchService.SearchAsync(request, cancellationToken);
        _logger.Info<MoviesController>(nameof(SearchMovies), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{movieId:int}")]
    public async Task<IActionResult> GetDetails([FromRoute] int movieId, CancellationToken cancellationToken)
    {
        Log.Information("( Log.Information ) Controller Movies -> GetDetails -> at {Time}", DateTime.UtcNow);

        _telemetry.TrackTrace($"( _telemetry.TrackTrace ) GetDetails called MovieId={movieId}");

        _logger.Info<MoviesController>(nameof(GetDetails), "( _logger.Info ) Request MovieId={MovieId}", movieId);

        var result = await _detailsService.GetDetailsAsync(new MovieDetailsRequest(movieId), cancellationToken);
        _logger.Info<MoviesController>(nameof(GetDetails), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{movieId:int}/cast")]
    public async Task<IActionResult> GetCast([FromRoute] int movieId, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetCast), "Request MovieId={MovieId}", movieId);
        var result = await _castService.GetCastAsync(new MovieCastRequest(movieId), cancellationToken);
        _logger.Info<MoviesController>(nameof(GetCast), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{movieId:int}/reviews")]
    public async Task<IActionResult> GetReviews([FromRoute] int movieId, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetReviews), "Request MovieId={MovieId}", movieId);
        var result = await _reviewsService.GetReviewsAsync(new MovieReviewsRequest(movieId), cancellationToken);
        _logger.Info<MoviesController>(nameof(GetReviews), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }
}
