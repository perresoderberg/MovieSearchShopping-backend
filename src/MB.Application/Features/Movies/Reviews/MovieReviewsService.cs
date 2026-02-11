using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies.Reviews;

public sealed class MovieReviewsService : IMovieReviewsService
{
    private readonly IMovieExternalClient _client;
    private readonly ILogger<MovieReviewsService> _logger;

    public MovieReviewsService(IMovieExternalClient client, ILogger<MovieReviewsService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<MovieReviewsResponse>> GetReviewsAsync(MovieReviewsRequest request, CancellationToken cancellationToken)
    {

        _logger.Info<MovieReviewsService>(nameof(GetReviewsAsync), "Start MovieId={MovieId}", request.MovieId);

        var idResult = MovieId.Create(request.MovieId);
        if (idResult.IsFailure)
        {
            _logger.Debug<MovieReviewsService>(nameof(GetReviewsAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<MovieReviewsResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetMovieReviewsAsync(idResult.Value!, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Debug<MovieReviewsService>(nameof(GetReviewsAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<MovieReviewsResponse>.Fail(result.Error);
        }

        List<MovieReviewDto> reviews = [.. result.Value!.Select(MovieReviewMapper.ToDto)];
        _logger.Info<MovieReviewsService>(nameof(GetReviewsAsync), "Done reviewsCount={Count}", reviews.Count);
        return Result<MovieReviewsResponse>.Ok(new MovieReviewsResponse(reviews));
    }
}
