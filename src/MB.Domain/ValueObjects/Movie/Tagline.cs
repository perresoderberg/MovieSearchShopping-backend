using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record Tagline : ValueObject
{
    private Tagline() { }
    private Tagline(string value) => Value = value;

    public string Value { get; }

    public static Result<Tagline?> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<Tagline?>.Ok(null);
        return Result<Tagline?>.Ok(new Tagline(value!.Trim()));
    }
}
