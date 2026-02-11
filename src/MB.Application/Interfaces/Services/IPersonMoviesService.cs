using MB.Application.Features.People.Movies;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IPersonMoviesService
{
    Task<Result<PersonMoviesResponse>> GetMoviesAsync(PersonMoviesRequest request, CancellationToken cancellationToken);
}
