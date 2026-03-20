using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

public sealed record Birthday : ValueObject
{
    private Birthday() { }
    private Birthday(DateOnly value) => Value = value;

    public DateOnly Value { get; }

    public static Result<Birthday?> CreateOptional(DateOnly? value) =>
        value is null ? Result<Birthday?>.Ok(null) : Result<Birthday?>.Ok(new Birthday(value.Value));
}
