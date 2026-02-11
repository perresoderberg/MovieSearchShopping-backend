using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Review;

[Owned]
public sealed record RatingScore : ValueObject
{
    private const decimal MinValue = 0m;
    private const decimal MaxValue = 10m;

    private RatingScore() { }
    private RatingScore(decimal value) => Value = value;

    public decimal Value { get; }

    public static Result<RatingScore?> CreateOptional(decimal? value)
    {
        if (value is null)
            return Result<RatingScore?>.Ok(null);
        return value < MinValue || value > MaxValue
            ? Result<RatingScore?>.Fail(DomainErrors.OutOfRange(nameof(RatingScore)))
            : Result<RatingScore?>.Ok(new RatingScore(value.Value));
    }
}
