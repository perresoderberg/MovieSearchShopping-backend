using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects;

[Owned]
public sealed record MoneyAmount : ValueObject
{
    private MoneyAmount() { } // EF Core needs this
    
    private MoneyAmount(long value) => Value = value;

    public long Value { get; }

    public static Result<MoneyAmount?> CreateOptional(long? value)
    {
        if (value is null)
        {
            return Result<MoneyAmount?>.Ok(null);
        }

        return value < 0
            ? Result<MoneyAmount?>.Fail(DomainErrors.OutOfRange(nameof(MoneyAmount)))
            : Result<MoneyAmount?>.Ok(new MoneyAmount(value.Value));
    }
}
