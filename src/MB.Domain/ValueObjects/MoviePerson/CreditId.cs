using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.MoviePerson;

public readonly record struct CreditId
{
    public string Value { get; }

    private CreditId(string value)
    {
        Value = value;
    }

    public static Result<CreditId> Create(string? value)
    {
        if (value.MissingValue())
        {
            return Result<CreditId>.Fail(DomainErrors.EmptyValue(nameof(CreditId)));
        }

        return Result<CreditId>.Ok(new CreditId(value!.Trim()));
    }
}
