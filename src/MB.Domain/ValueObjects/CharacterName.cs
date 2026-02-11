using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects;

[Owned]
public sealed record CharacterName : ValueObject
{
    private CharacterName() { } // EF Core needs this
    
    private CharacterName(string value) => Value = value;

    public string Value { get; }

    public static Result<CharacterName?> CreateOptional(string? value)
    {
        if (value.MissingValue())
        {
            return Result<CharacterName?>.Ok(null);
        }

        return Result<CharacterName?>.Ok(new CharacterName(value!.Trim()));
    }
}
