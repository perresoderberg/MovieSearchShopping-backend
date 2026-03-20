using MB.Application.Features.Movies.Commands;
using MB.Application.Features.Movies.Requests;
using MB.Application.Features.Movies.Response;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Persistence;

public interface IMovieApplicationService
{
    Task<Result<MovieDetailsResponse>> HandleGetMovieDetailsAsync(MovieDetailsRequest request, CancellationToken ct);
    Task<Result<string>> UpdateAsync(UpdateMovieCommand command, CancellationToken ct);
}
