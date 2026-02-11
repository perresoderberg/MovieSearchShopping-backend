using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects;

public sealed record CreditId : ValueObject
{
    private CreditId(string value) => Value = value;

    public string Value { get; }

    public static Result<CreditId> Create(string? value)
    {
        if (value.MissingValue())
        {
            return Result<CreditId>.Fail(DomainErrors.EmptyValue(nameof(CreditId)));
        }

        return Result<CreditId>.Ok(new CreditId(value!.Trim()));
    }
}
