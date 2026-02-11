using MB.Application.Features.Movies.Cast;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMovieCastService
{
    Task<Result<MovieCastResponse>> GetCastAsync(MovieCastRequest request, CancellationToken cancellationToken);
}
