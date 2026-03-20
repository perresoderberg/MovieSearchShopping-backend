using MB.Application.Features.Reviews.ByMovie;
using MB.Application.Features.Reviews.Details;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IReviewsQueryService
{
    Task<Result<GetReviewsByMovieResponse>> GetByMovieAsync(
        GetReviewsByMovieRequest request,
        CancellationToken ct);

    Task<Result<ReviewDetailsResponse>> GetDetailsAsync(
        ReviewDetailsRequest request,
        CancellationToken ct);
}