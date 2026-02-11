using MB.Domain.Common;
using MB.Extensions;

namespace MB.Domain.ValueObjects.Review;

public sealed record ReviewId : ValueObject
{
    private ReviewId(string value) => Value = value;

    public string Value { get; }

    public static Result<ReviewId> Create(string? value)
    {
        if (value.MissingValue())
            return Result<ReviewId>.Fail(DomainErrors.EmptyValue(nameof(ReviewId)));
        return Result<ReviewId>.Ok(new ReviewId(value!.Trim()));
    }
}
