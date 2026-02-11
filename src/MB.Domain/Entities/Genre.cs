using MB.Domain.Common;

namespace MB.Domain.Entities;

/// <summary>Genre row: Id (PK), MovieGenreId (TMDB id), Name.</summary>
public sealed class Genre
{
    private Genre() { }

    private Genre(int id, int movieGenreId, string name)
    {
        Id = id;
        MovieGenreId = movieGenreId;
        Name = name;
    }

    public int Id { get; private set; }
    public int MovieGenreId { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public static Result<Genre> Create(int movieGenreId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<Genre>.Fail(DomainErrors.InvalidValue(nameof(Name)));
        return Result<Genre>.Ok(new Genre(0, movieGenreId, name.Trim()));
    }

    /// <summary>For EF seeding / existing rows.</summary>
    public static Genre WithId(int id, int movieGenreId, string name) =>
        new Genre(id, movieGenreId, name.Trim());
}
