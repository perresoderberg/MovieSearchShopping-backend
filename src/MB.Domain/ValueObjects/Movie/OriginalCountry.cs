using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record OriginalCountry : ValueObject
{
    private OriginalCountry() { }
    private OriginalCountry(string value) => Value = value;

    public string Value { get; }

    public static Result<OriginalCountry?> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<OriginalCountry?>.Ok(null);
        var trimmed = value!.Trim();
        if (trimmed.Length > 10)
            return Result<OriginalCountry?>.Fail(DomainErrors.InvalidValue(nameof(OriginalCountry)));
        return Result<OriginalCountry?>.Ok(new OriginalCountry(trimmed));
    }
}
