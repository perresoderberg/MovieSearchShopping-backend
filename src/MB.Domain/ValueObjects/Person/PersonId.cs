using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Person;

public readonly record struct PersonId
{
    public int Value { get; }

    private PersonId(int value)
    {
        Value = value;
    }

    public static Result<PersonId> Create(int value) =>
        value <= 0 ? Result<PersonId>.Fail(DomainErrors.OutOfRange(nameof(PersonId))) : Result<PersonId>.Ok(new PersonId(value));
}