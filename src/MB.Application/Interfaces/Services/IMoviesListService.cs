using MB.Application.Features.Movies.List;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMoviesListService
{
    Task<Result<GetAllMoviesResponse>> GetAllAsync(GetAllMoviesRequest request, CancellationToken cancellationToken);
}
