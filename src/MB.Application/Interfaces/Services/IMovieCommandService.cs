using MB.Application.Features.Movies.Requests;
using MB.Domain.Common;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Movie;

namespace MB.Application.Interfaces.Services
{
    public interface IMovieCommandService
    {
        Task<Result> SyncMovieDetailsAsync(MovieId movieId, CancellationToken ct);
        Task<Result<string>> UpdateAsync(int id, UpdateMovieRequest request, string? etag, CancellationToken ct);
        Task SyncCreditsAsync(MovieId movieId, IEnumerable<MovieCreditModel> credits, CancellationToken ct);
        Task<Result> DeleteAsync(int movieId, CancellationToken ct);
    }
}
