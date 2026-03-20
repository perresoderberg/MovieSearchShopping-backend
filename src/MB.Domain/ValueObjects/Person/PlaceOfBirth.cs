using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.Person;

public sealed record PlaceOfBirth : ValueObject
{
    private PlaceOfBirth() { }
    private PlaceOfBirth(string value) => Value = value;

    public string Value { get; }

    public static Result<PlaceOfBirth> Create(string? value)
    {
        if (value.MissingValue())
            return Result<PlaceOfBirth>.Fail(DomainErrors.EmptyValue(nameof(PlaceOfBirth)));
        return Result<PlaceOfBirth>.Ok(new PlaceOfBirth(value!.Trim()));
    }
    public static Result<PlaceOfBirth> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<PlaceOfBirth?>.Ok(null);

        return Result<PlaceOfBirth>.Ok(new PlaceOfBirth(value!.Trim()));
    }
    
}
