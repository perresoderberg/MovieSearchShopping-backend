using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

public sealed record ReleaseDate : ValueObject
{
    private ReleaseDate() { }
    private ReleaseDate(DateOnly value) => Value = value;

    public DateOnly Value { get; }

    public static Result<ReleaseDate?> CreateOptional(DateOnly? value) =>
        value is null ? Result<ReleaseDate?>.Ok(null) : Result<ReleaseDate?>.Ok(new ReleaseDate(value.Value));
}
