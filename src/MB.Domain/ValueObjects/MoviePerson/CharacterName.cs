using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.MoviePerson;

public sealed record CharacterName : ValueObject
{
    private CharacterName() { }
    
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
