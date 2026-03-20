using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.Person;

public sealed record Biography : ValueObject
{
    private Biography() { }
    private Biography(string value) => Value = value;

    public string Value { get; }

    public static Result<Biography> Create(string? value)
    {
        if (value.MissingValue())
            return Result<Biography>.Fail(DomainErrors.EmptyValue(nameof(Biography)));
        return Result<Biography>.Ok(new Biography(value!.Trim()));
    }
    public static Result<Biography> CreateOptional(string? value)
    {
        if (value.MissingValue())
            return Result<Biography?>.Ok(null);

        return Result<Biography>.Ok(new Biography(value!.Trim()));
    }
}
