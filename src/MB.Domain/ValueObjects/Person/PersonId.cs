using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Person;

public sealed record PersonId : ValueObject
{
    private PersonId(int value) => Value = value;

    public int Value { get; }

    public static Result<PersonId> Create(int value) =>
        value <= 0 ? Result<PersonId>.Fail(DomainErrors.OutOfRange(nameof(PersonId))) : Result<PersonId>.Ok(new PersonId(value));
}
