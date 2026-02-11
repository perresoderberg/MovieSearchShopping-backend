using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Person;

[Owned]
public sealed record ImagePath : ValueObject
{
    private ImagePath() { }
    private ImagePath(string value) => Value = value;

    public string Value { get; }

    public static Result<ImagePath?> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<ImagePath?>.Ok(null);
        var trimmed = value!.Trim();
        if (!trimmed.StartsWith('/'))
            return Result<ImagePath?>.Fail(DomainErrors.InvalidValue(nameof(ImagePath)));
        return Result<ImagePath?>.Ok(new ImagePath(trimmed));
    }
}
