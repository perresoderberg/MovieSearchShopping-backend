using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects;

[Owned]
public sealed record LanguageCode : ValueObject
{
    private LanguageCode() { } // EF Core needs this
    
    private LanguageCode(string value) => Value = value;

    public string Value { get; }

    public static Result<LanguageCode> Create(string? value)
    {
        if (value.MissingValue())
        {
            return Result<LanguageCode>.Fail(DomainErrors.EmptyValue(nameof(LanguageCode)));
        }

        var trimmed = value!.Trim();
        if (trimmed.Length != 2)
        {
            return Result<LanguageCode>.Fail(DomainErrors.InvalidValue(nameof(LanguageCode)));
        }

        return Result<LanguageCode>.Ok(new LanguageCode(trimmed.ToLowerInvariant()));
    }
}
