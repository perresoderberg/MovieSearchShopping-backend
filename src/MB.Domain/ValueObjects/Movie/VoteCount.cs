using MB.Domain.Common;

namespace MB.Domain.ValueObjects.Movie;

public sealed record VoteCount : ValueObject
{
    private const int MinValue = 0;
    private const int MaxValue = 1_000_000;

    private VoteCount() { }
    private VoteCount(int value) => Value = value;

    public int Value { get; }

    public static Result<VoteCount?> CreateOptional(int? value)
    {
        if (value is null)
            return Result<VoteCount?>.Ok(null);
        return value < MinValue || value > MaxValue
            ? Result<VoteCount?>.Fail(DomainErrors.OutOfRange(nameof(VoteCount)))
            : Result<VoteCount?>.Ok(new VoteCount(value.Value));
    }
}
