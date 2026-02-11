using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Review;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Reviews.Details;

public sealed class ReviewDetailsService : IReviewDetailsService
{
    private readonly IMovieExternalClient _client;
    private readonly ILogger<ReviewDetailsService> _logger;

    public ReviewDetailsService(IMovieExternalClient client, ILogger<ReviewDetailsService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<ReviewDetailsResponse>> GetDetailsAsync(ReviewDetailsRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<ReviewDetailsService>(nameof(GetDetailsAsync), "Start ReviewId={ReviewId}", request.ReviewId);

        var idResult = ReviewId.Create(request.ReviewId);
        if (idResult.IsFailure)
        {
            _logger.Debug<ReviewDetailsService>(nameof(GetDetailsAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<ReviewDetailsResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetReviewDetailsAsync(idResult.Value!, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Debug<ReviewDetailsService>(nameof(GetDetailsAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<ReviewDetailsResponse>.Fail(result.Error);
        }

        var details = result.Value!;
        _logger.Info<ReviewDetailsService>(nameof(GetDetailsAsync), "Done ReviewId={ReviewId}", request.ReviewId);
        return Result<ReviewDetailsResponse>.Ok(new ReviewDetailsResponse(
            details.Id.Value,
            details.AvatarPath?.Value,
            details.Url.Value.ToString()));
    }
}
