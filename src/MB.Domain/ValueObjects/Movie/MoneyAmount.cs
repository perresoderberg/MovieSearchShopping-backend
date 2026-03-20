using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;
public sealed record MoneyAmount : ValueObject
{
    private MoneyAmount() { } // EF Core needs this
    
    private MoneyAmount(decimal value) => Value = value;

    public decimal Value { get; }

    public static Result<MoneyAmount?> CreateOptional(decimal? value)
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
