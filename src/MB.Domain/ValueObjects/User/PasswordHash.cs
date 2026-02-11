using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.User;

[Owned]
public sealed record PasswordHash : ValueObject
{
    private PasswordHash() { }
    private PasswordHash(string value) => Value = value;

    public string Value { get; }

    public static Result<PasswordHash?> Create(string? value)
    {
        if (value.MissingValue())
            return Result<PasswordHash?>.Fail(DomainErrors.InvalidValue(nameof(PasswordHash)));
        var trimmed = value!.Trim();
        if (trimmed.Length < 20 || trimmed.Length > 256)
            return Result<PasswordHash?>.Fail(DomainErrors.InvalidValue(nameof(PasswordHash)));
        return Result<PasswordHash?>.Ok(new PasswordHash(trimmed));
    }
}
