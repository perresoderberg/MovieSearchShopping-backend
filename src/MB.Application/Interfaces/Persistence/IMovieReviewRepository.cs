using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;

namespace MB.Application.Interfaces.Persistence;

public interface IMovieReviewRepository
{
    Task<bool> ExistsForMovie(MovieId movieId, CancellationToken ct);

    Task UpsertReviewAsync(MovieReview review, CancellationToken ct);
}
