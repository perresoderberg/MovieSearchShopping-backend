using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record ImdbId : ValueObject
{
    private ImdbId() { }
    private ImdbId(string value) => Value = value;

    public string Value { get; }

    public static Result<ImdbId?> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<ImdbId?>.Ok(null);
        var trimmed = value!.Trim();
        if (trimmed.Length > 20)
            return Result<ImdbId?>.Fail(DomainErrors.InvalidValue(nameof(ImdbId)));
        return Result<ImdbId?>.Ok(new ImdbId(trimmed));
    }
}
