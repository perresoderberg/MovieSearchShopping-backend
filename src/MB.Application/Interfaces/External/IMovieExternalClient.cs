using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;

namespace MB.Application.Interfaces.External;

public interface IMovieExternalClient
{
    Task<Result<IReadOnlyList<Movie>>> FindMoviesByNameAsync(
        SearchByNameQuery query,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<Movie>>> FindMoviesByFiltersAsync(
        SearchByFiltersQuery query,
        CancellationToken cancellationToken);

    Task<Result<GetMovieDetailsResult>> GetMovieDetailsAsync(MovieId movieId, CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<MovieCastMember>>> GetMovieCastAsync(
        MovieId movieId,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<Movie>>> GetPersonMoviesAsync(
        PersonId personId,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<PersonImage>>> GetPersonImagesAsync(
        PersonId personId,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<MovieReview>>> GetMovieReviewsAsync(
        MovieId movieId,
        CancellationToken cancellationToken);

    Task<Result<ReviewDetails>> GetReviewDetailsAsync(
        ReviewId reviewId,
        CancellationToken cancellationToken);
}
