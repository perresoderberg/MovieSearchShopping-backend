using MB.Application.Features.Movies.Search;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IMovieSearchService
{
    Task<Result<SearchMoviesResponse>> SearchAsync(SearchMoviesRequest request, CancellationToken cancellationToken);
}
