using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;

namespace MB.Domain.Entities;

public sealed class MovieGenres
{
    private MovieGenres() { }

    private MovieGenres(MovieId movieId, int genreId)
    {
        MovieId = movieId;
        GenreId = genreId;
    }

    public MovieId MovieId { get; private set; } = default!;
    public int GenreId { get; private set; }
    public Genre Genre { get; private set; } = default!;

    public static Result<MovieGenres> Create(MovieId movieId, int genreId)
    {
        if (movieId == default)
            return Result<MovieGenres>.Fail(DomainErrors.NullValue(nameof(MovieId)));
        if (genreId <= 0)
            return Result<MovieGenres>.Fail(DomainErrors.InvalidValue(nameof(GenreId)));
        return Result<MovieGenres>.Ok(new MovieGenres(movieId, genreId));
    }
}
