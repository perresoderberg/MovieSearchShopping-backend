using MB.Application.External;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;

namespace MB.Application.Interfaces.External;

public interface IExternalClient
{
    Task<Result<IReadOnlyList<Movie>>> FindMoviesByNameAsync(SearchByNameQuery query, CancellationToken ct);

    Task<Result<IReadOnlyList<Movie>>> FindMoviesByFiltersAsync(SearchByFiltersQuery query, CancellationToken ct);

    Task<Result<GetMovieDetailsResult>> GetMovieDetailsAsync(MovieId movieId, CancellationToken ct);
    Task<Result<Person>> GetPersonDetailsAsync(PersonId personId, CancellationToken ct);

    Task<Result<IReadOnlyList<MovieCreditModel>>> GetMovieCreditAsync(MovieId movieId, CancellationToken ct);

    Task<Result<IReadOnlyList<Movie>>> GetPersonMoviesAsync(PersonId personId, CancellationToken ct);

    Task<Result<IReadOnlyList<PersonImageModel>>> GetPersonImagesAsync(PersonId personId, CancellationToken ct);

    Task<Result<IReadOnlyList<MovieReview>>> GetMovieReviewsAsync(MovieId movieId, CancellationToken ct);

    Task<Result<ReviewDetailsModel>> GetReviewDetailsAsync(ReviewId reviewId, CancellationToken ct);
}
