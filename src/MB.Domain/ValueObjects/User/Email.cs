using System.Text.RegularExpressions;
using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.User;

[Owned]
public sealed record Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private Email() { }
    private Email(string value) => Value = value;

    public string Value { get; }

    public static Result<Email?> Create(string? value)
    {
        if (value.MissingValue())
            return Result<Email?>.Fail(DomainErrors.InvalidValue(nameof(Email)));
        var trimmed = value!.Trim();
        if (trimmed.Length > 320 || !EmailRegex.IsMatch(trimmed))
            return Result<Email?>.Fail(DomainErrors.InvalidValue(nameof(Email)));
        return Result<Email?>.Ok(new Email(trimmed.ToLowerInvariant()));
    }
}
