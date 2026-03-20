using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.Person;

public sealed record PersonName : ValueObject
{
    private PersonName() { }
    private PersonName(string value) => Value = value;

    public string Value { get; }

    public static Result<PersonName> Create(string? value)
    {
        if (value.MissingValue())
            return Result<PersonName>.Fail(DomainErrors.EmptyValue(nameof(PersonName)));
        return Result<PersonName>.Ok(new PersonName(value!.Trim()));
    }
}
