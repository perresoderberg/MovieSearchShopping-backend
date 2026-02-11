using MB.Application.Features.Movies.Reviews;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMovieReviewsService
{
    Task<Result<MovieReviewsResponse>> GetReviewsAsync(MovieReviewsRequest request, CancellationToken cancellationToken);
}
