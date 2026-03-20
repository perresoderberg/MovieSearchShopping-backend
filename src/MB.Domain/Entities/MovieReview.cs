using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Review;

namespace MB.Domain.Entities;

public sealed record class MovieReview
{
    private MovieReview()
    {
        Id = default;
        MovieId = default;
        Author = default!;
        Content = default!;
    }

    private MovieReview(
                ReviewId id, 
                MovieId movieId, 
                ReviewAuthor author, 
                RatingScore? rating, 
                ReviewContent content
            )
    {
        Id = id;
        MovieId = movieId;
        Author = author;
        Rating = rating;
        Content = content;
    }

    public ReviewId Id { get; private set; }
    public MovieId MovieId { get; private set; }
    public ReviewAuthor Author { get; private set; }
    public RatingScore? Rating { get; private set; }
    public ReviewContent Content { get; private set; }

    public static Result<MovieReview> Create(
        ReviewId id,
        MovieId movieId,
        ReviewAuthor author,
        RatingScore? rating,
        ReviewContent content)
    {
        if (id == default || movieId == default || author is null || content is null)
        {
            return Result<MovieReview>.Fail(DomainErrors.NullValue(nameof(MovieReview)));
        }

        return Result<MovieReview>.Ok(new MovieReview(id, movieId, author, rating, content));
    }
}
