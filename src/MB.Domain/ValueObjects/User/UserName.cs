using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.User;

[Owned]
public sealed record UserName : ValueObject
{
    private UserName() { }
    private UserName(string value) => Value = value;

    public string Value { get; }

    public static Result<UserName?> Create(string? value)
    {
        if (value.MissingValue())
            return Result<UserName?>.Fail(DomainErrors.InvalidValue(nameof(UserName)));
        var trimmed = value!.Trim();
        if (trimmed.Length < 2 || trimmed.Length > 100)
            return Result<UserName?>.Fail(DomainErrors.InvalidValue(nameof(UserName)));
        return Result<UserName?>.Ok(new UserName(trimmed));
    }
}
