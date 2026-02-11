using MB.Application.Features.Reviews.Details;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IReviewDetailsService
{
    Task<Result<ReviewDetailsResponse>> GetDetailsAsync(ReviewDetailsRequest request, CancellationToken cancellationToken);
}
