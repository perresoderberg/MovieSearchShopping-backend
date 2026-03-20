using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

public sealed record Deathday : ValueObject
{
    private Deathday() { }
    private Deathday(DateOnly value) => Value = value;

    public DateOnly Value { get; }

    public static Result<Deathday?> CreateOptional(DateOnly? value) =>
        value is null ? Result<Deathday?>.Ok(null) : Result<Deathday?>.Ok(new Deathday(value.Value));
}
