using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record RuntimeMinutes : ValueObject
{
    private RuntimeMinutes() { }
    private RuntimeMinutes(int value) => Value = value;

    public int Value { get; }

    public static Result<RuntimeMinutes?> CreateOptional(int? value)
    {
        if (value is null)
            return Result<RuntimeMinutes?>.Ok(null);
        return value <= 0
            ? Result<RuntimeMinutes?>.Fail(DomainErrors.OutOfRange(nameof(RuntimeMinutes)))
            : Result<RuntimeMinutes?>.Ok(new RuntimeMinutes(value.Value));
    }
}
