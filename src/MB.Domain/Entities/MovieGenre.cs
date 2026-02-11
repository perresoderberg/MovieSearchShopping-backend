using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;

namespace MB.Domain.Entities;

/// <summary>Junction: MovieId + GenreId (links Movies to Genres).</summary>
public sealed class MovieGenreLink
{
    private MovieGenreLink() { }

    private MovieGenreLink(MovieId movieId, int genreId)
    {
        MovieId = movieId;
        GenreId = genreId;
    }

    public MovieId MovieId { get; private set; } = null!;
    public int GenreId { get; private set; }

    public static Result<MovieGenreLink> Create(MovieId movieId, int genreId)
    {
        if (movieId is null)
            return Result<MovieGenreLink>.Fail(DomainErrors.NullValue(nameof(MovieId)));
        if (genreId <= 0)
            return Result<MovieGenreLink>.Fail(DomainErrors.InvalidValue(nameof(GenreId)));
        return Result<MovieGenreLink>.Ok(new MovieGenreLink(movieId, genreId));
    }
}
