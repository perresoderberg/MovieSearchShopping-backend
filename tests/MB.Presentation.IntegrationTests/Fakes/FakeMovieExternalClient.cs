using MB.Application.External;
using MB.Application.Interfaces.External;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;
using MB.Presentation.IntegrationTests.Data;

namespace MB.Presentation.IntegrationTests.Fakes;

/// <summary>
/// Fake implementation of IMovieExternalClient that returns deterministic test data
/// instead of making real HTTP calls to TMDB.
/// </summary>
public class FakeMovieExternalClient : IExternalClient
{
    public Task<Result<IReadOnlyList<Movie>>> FindMoviesByNameAsync(
        SearchByNameQuery query,
        CancellationToken cancellationToken)
    {
        var movies = TestData.GetMovies();
        var title = query.Title.Value.ToLowerInvariant();

        // Find movies matching the title
        IReadOnlyList<Movie> matchingMovies = [.. movies
            .Where(m => m.Title.Value.ToLowerInvariant().Contains(title))];

        return Task.FromResult(Result<IReadOnlyList<Movie>>.Ok(matchingMovies));
    }

    public Task<Result<IReadOnlyList<Movie>>> FindMoviesByFiltersAsync(
        SearchByFiltersQuery query,
        CancellationToken cancellationToken)
    {
        var movies = TestData.GetMovies();
        
        // Apply filters
        var filtered = movies.AsEnumerable();

        if (query.ReleaseDateGte.HasValue)
        {
            filtered = filtered.Where(m => m.ReleaseDate?.Value >= query.ReleaseDateGte.Value);
        }

        if (query.ReleaseDateLte.HasValue)
        {
            filtered = filtered.Where(m => m.ReleaseDate?.Value <= query.ReleaseDateLte.Value);
        }

        if (query.VoteAverageGte.HasValue)
        {
            filtered = filtered.Where(m => m.VoteAverage?.Value >= query.VoteAverageGte.Value);
        }

        if (query.VoteAverageLte.HasValue)
        {
            filtered = filtered.Where(m => m.VoteAverage?.Value <= query.VoteAverageLte.Value);
        }

        if (query.VoteCountGte.HasValue)
        {
            filtered = filtered.Where(m => m.VoteCount?.Value >= query.VoteCountGte.Value);
        }

        if (query.VoteCountLte.HasValue)
        {
            filtered = filtered.Where(m => m.VoteCount?.Value <= query.VoteCountLte.Value);
        }

        IReadOnlyList<Movie> filteredMovies = [.. filtered];
        return Task.FromResult(Result<IReadOnlyList<Movie>>.Ok(filteredMovies));
    }

    public Task<Result<GetMovieDetailsResult>> GetMovieDetailsAsync(MovieId movieId, CancellationToken cancellationToken)
    {
        var movies = TestData.GetMovies();
        var movie = movies.FirstOrDefault(m => m.Id.Value == movieId.Value);

        if (movie == null)
        {
            return Task.FromResult(Result<GetMovieDetailsResult>.Fail(DomainErrors.NotFound(nameof(Movie))));
        }

        var result = new GetMovieDetailsResult(movie, Array.Empty<int>());
        return Task.FromResult(Result<GetMovieDetailsResult>.Ok(result));
    }

    public Task<Result<IReadOnlyList<MovieCreditModel>>> GetMovieCreditAsync(
        MovieId movieId,
        CancellationToken cancellationToken)
    {
        var cast = TestData.GetCastForMovie(movieId.Value);

        if (cast.Count == 0)
        {
            // Return empty list for movies without cast data
            return Task.FromResult(Result<IReadOnlyList<MovieCreditModel>>.Ok(
                Array.Empty<MovieCreditModel>() as IReadOnlyList<MovieCreditModel>));
        }

        return Task.FromResult(Result<IReadOnlyList<MovieCreditModel>>.Ok(cast as IReadOnlyList<MovieCreditModel>));
    }

    public Task<Result<IReadOnlyList<Movie>>> GetPersonMoviesAsync(
        PersonId personId,
        CancellationToken cancellationToken)
    {
        var movies = TestData.GetMoviesForPerson(personId.Value);

        if (movies.Count == 0)
        {
            // Return empty list if person not found or has no movies
            return Task.FromResult(Result<IReadOnlyList<Movie>>.Ok(
                Array.Empty<Movie>() as IReadOnlyList<Movie>));
        }

        return Task.FromResult(Result<IReadOnlyList<Movie>>.Ok(movies as IReadOnlyList<Movie>));
    }

    public Task<Result<Person>> GetPersonDetailsAsync(
        PersonId personId,
        CancellationToken cancellationToken)
    {
        var people = TestData.GetPeople();

        var person = people.FirstOrDefault(p => p.Id.Value == personId.Value);

        if (person is null)
        {
            return Task.FromResult(
                Result<Person>.Fail(
                    DomainErrors.NotFound(nameof(Person))));
        }

        return Task.FromResult(
            Result<Person>.Ok(person));
    }


    public Task<Result<IReadOnlyList<PersonImageModel>>> GetPersonImagesAsync(
        PersonId personId,
        CancellationToken cancellationToken)
    {
        var images = TestData.GetImagesForPerson(personId.Value);

        if (images.Count == 0)
        {
            // Return empty list if person not found or has no images
            return Task.FromResult(Result<IReadOnlyList<PersonImageModel>>.Ok(
                Array.Empty<PersonImageModel>() as IReadOnlyList<PersonImageModel>));
        }

        return Task.FromResult(Result<IReadOnlyList<PersonImageModel>>.Ok(images as IReadOnlyList<PersonImageModel>));
    }

    public Task<Result<IReadOnlyList<MovieReview>>> GetMovieReviewsAsync(
        MovieId movieId,
        CancellationToken cancellationToken)
    {
        var reviews = TestData.GetReviewsForMovie(movieId.Value);

        if (reviews.Count == 0)
        {
            // Return empty list for movies without reviews
            return Task.FromResult(Result<IReadOnlyList<MovieReview>>.Ok(
                Array.Empty<MovieReview>() as IReadOnlyList<MovieReview>));
        }

        return Task.FromResult(Result<IReadOnlyList<MovieReview>>.Ok(reviews as IReadOnlyList<MovieReview>));
    }

    public Task<Result<ReviewDetailsModel>> GetReviewDetailsAsync(
        ReviewId reviewId,
        CancellationToken cancellationToken)
    {
        // Check if the review ID exists in our test data
        if (!TestData.ReviewIds.Contains(reviewId.Value))
        {
            return Task.FromResult(Result<ReviewDetailsModel>.Fail(DomainErrors.NotFound(nameof(ReviewDetailsModel))));
        }

        var details = TestData.GetReviewDetails(reviewId.Value);
        return Task.FromResult(Result<ReviewDetailsModel>.Ok(details));
    }
}
