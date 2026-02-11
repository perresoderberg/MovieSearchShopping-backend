using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

/// <summary>Value object representing a genre (MovieGenreId + Name), e.g. for DTOs.</summary>
public sealed record MovieGenre : ValueObject
{
    private MovieGenre(int movieGenreId, string name)
    {
        MovieGenreId = movieGenreId;
        Name = name;
    }

    public int MovieGenreId { get; }
    public string Name { get; }

    public static Result<MovieGenre> Create(int movieGenreId, string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<MovieGenre>.Fail(DomainErrors.InvalidValue(nameof(Name)));
        return Result<MovieGenre>.Ok(new MovieGenre(movieGenreId, name.Trim()));
    }
}
