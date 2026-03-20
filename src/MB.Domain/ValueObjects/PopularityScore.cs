using MB.Domain.Common;

namespace MB.Domain.ValueObjects;

public sealed record PopularityScore : ValueObject
{
    private PopularityScore() { } // EF Core needs this
    
    private PopularityScore(double value) => Value = value;

    public double Value { get; }

    public static Result<PopularityScore?> CreateOptional(double? value)
    {
        if (value is null)
        {
            return Result<PopularityScore?>.Ok(null);
        }

        return value < 0
            ? Result<PopularityScore?>.Fail(DomainErrors.OutOfRange(nameof(PopularityScore)))
            : Result<PopularityScore?>.Ok(new PopularityScore(value.Value));
    }
}
