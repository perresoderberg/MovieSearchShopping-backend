using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Movie;

[Owned]
public sealed record VoteAverage : ValueObject
{
    private const decimal MinValue = 0m;
    private const decimal MaxValue = 10m;

    private VoteAverage() { }
    private VoteAverage(decimal value) => Value = value;

    public decimal Value { get; }

    public static Result<VoteAverage?> CreateOptional(decimal? value)
    {
        if (value is null)
            return Result<VoteAverage?>.Ok(null);
        return value < MinValue || value > MaxValue
            ? Result<VoteAverage?>.Fail(DomainErrors.OutOfRange(nameof(VoteAverage)))
            : Result<VoteAverage?>.Ok(new VoteAverage(value.Value));
    }
}
