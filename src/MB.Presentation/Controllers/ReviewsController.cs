using MB.Application.Features.Reviews.ByMovie;
using MB.Application.Features.Reviews.Details;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/reviews")]
public sealed class ReviewsController : ApiControllerBase
{
    private readonly IReviewDetailsService _detailsService;
    private readonly IReviewsByMovieService _byMovieService;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(IReviewDetailsService detailsService, IReviewsByMovieService byMovieService, ILogger<ReviewsController> logger)
    {
        _detailsService = detailsService;
        _byMovieService = byMovieService;
        _logger = logger;
    }

    [HttpGet("movie/{movieId:int}")]
    public async Task<IActionResult> GetByMovie([FromRoute] int movieId, [FromQuery] GetReviewsByMovieRequest request, CancellationToken cancellationToken)
    {
        var req = request with { MovieId = movieId };
        _logger.Info<ReviewsController>(nameof(GetByMovie), "Request MovieId={MovieId}", movieId);
        var result = await _byMovieService.GetByMovieAsync(req, cancellationToken);
        _logger.Info<ReviewsController>(nameof(GetByMovie), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }

    [HttpGet("{reviewId}")]
    public async Task<IActionResult> GetDetails([FromRoute] string reviewId, CancellationToken cancellationToken)
    {
        _logger.Info<ReviewsController>(nameof(GetDetails), "Request ReviewId={ReviewId}", reviewId);
        var result = await _detailsService.GetDetailsAsync(new ReviewDetailsRequest(reviewId), cancellationToken);
        _logger.Info<ReviewsController>(nameof(GetDetails), "Result success={IsSuccess}", result.IsSuccess);
        return HandleResult(result);
    }
}
