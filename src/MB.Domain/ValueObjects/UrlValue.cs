using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects;

[Owned]
public sealed record UrlValue : ValueObject
{
    private UrlValue() { } // EF Core needs this
    
    private UrlValue(Uri value) => Value = value;

    public Uri Value { get; }

    public static Result<UrlValue?> CreateOptional(string? value)
    {
        if (value.MissingValue())
        {
            return Result<UrlValue?>.Ok(null);
        }

        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            ? Result<UrlValue?>.Ok(new UrlValue(uri))
            : Result<UrlValue?>.Fail(DomainErrors.InvalidValue(nameof(UrlValue)));
    }
}
