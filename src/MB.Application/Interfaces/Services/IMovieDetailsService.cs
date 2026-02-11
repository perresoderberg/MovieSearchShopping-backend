using MB.Application.Features.Movies.Details;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMovieDetailsService
{
    Task<Result<MovieDetailsResponse>> GetDetailsAsync(MovieDetailsRequest request, CancellationToken cancellationToken);
}
