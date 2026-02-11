using MB.Application.Features.Reviews.ByMovie;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IReviewsByMovieService
{
    Task<Result<GetReviewsByMovieResponse>> GetByMovieAsync(GetReviewsByMovieRequest request, CancellationToken cancellationToken);
}
