using Asp.Versioning;
using MB.Application.Features.Movies.Commands;
using MB.Application.Features.Movies.Requests;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Application.Utilities;
using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/movies")]
public sealed class MoviesController : ApiControllerBase
{
    private readonly IMovieApplicationService _movieApplicationService;
    private readonly IMovieQueryService _movieQueryService;
    private readonly IMovieCommandService _movieCommandService;
    private readonly ILogger<MoviesController> _logger;
    private readonly TelemetryClient _telemetry;

    public MoviesController(
        IMovieQueryService movieQueryService,
        ILogger<MoviesController> logger,
        TelemetryClient telemetry,
        IMovieCommandService movieCommandService,
        IMovieApplicationService movieApplicationService)
    {
        _movieQueryService = movieQueryService;
        _logger = logger;
        _telemetry = telemetry;
        _movieCommandService = movieCommandService;
        _movieApplicationService = movieApplicationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetAll), "Request {@Request}", request);
        var result = await _movieQueryService.GetAllAsync(request, cancellationToken);
        _logger.Info<MoviesController>(nameof(GetAll), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchMovies([FromBody] SearchMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(SearchMovies), "Request {@Request}", request);
        var result = await _movieQueryService.SearchAsync(request, cancellationToken);
        _logger.Info<MoviesController>(nameof(SearchMovies), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    

    [HttpGet("{movieId:int}")]
    public async Task<IActionResult> GetDetails([FromRoute] int movieId, CancellationToken ct)
    {
        Log.Information("Controller Movies -> GetDetails -> at {Time}", DateTime.UtcNow);

        _telemetry.TrackTrace($"( _telemetry.TrackTrace ) GetDetails called MovieId={movieId}");

        _logger.Info<MoviesController>(nameof(GetDetails), "( _logger.Info ) Request MovieId={MovieId}", movieId);

        var request = new MovieDetailsRequest(movieId);

        var result = await _movieApplicationService.HandleGetMovieDetailsAsync(request, ct);

        _logger.Info<MoviesController>(nameof(GetDetails), "Result success={IsSuccess}", result.IsSuccess);

        if (result.IsSuccess)
        {
            Response.Headers.ETag =
                ETagHelper.ToETag(result.Value!.Movie.RowVersion);
        }

        return HandleResult(result);
    }

    [HttpGet("{movieId:int}/cast")]
    public async Task<IActionResult> GetCast([FromRoute] int movieId, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetCast), "Request MovieId={MovieId}", movieId);
        var result = await _movieQueryService.GetCreditAsync(new MovieCastRequest(movieId), cancellationToken);
        _logger.Info<MoviesController>(nameof(GetCast), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{movieId:int}/reviews")]
    public async Task<IActionResult> GetReviews([FromRoute] int movieId, CancellationToken cancellationToken)
    {
        _logger.Info<MoviesController>(nameof(GetReviews), "Request MovieId={MovieId}", movieId);
        var result = await _movieQueryService.GetReviewsAsync(new MovieReviewsRequest(movieId), cancellationToken);
        _logger.Info<MoviesController>(nameof(GetReviews), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMovie(int id, UpdateMovieRequest request, CancellationToken ct)
    {
        var etag = Request.Headers.IfMatch.FirstOrDefault();
                
        var command = new UpdateMovieCommand(id, request, etag);
        var result = await _movieApplicationService.UpdateAsync(command, ct);

        if (result.IsFailure)
            return Problem(result.Error.Message);

        Response.Headers.ETag = result.Value;

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMovie(int id, CancellationToken ct)
    {
        var result = await _movieCommandService.DeleteAsync(id, ct);

        if (result.IsFailure)
            return Problem(result.Error.Message);

        return NoContent();
    }
}