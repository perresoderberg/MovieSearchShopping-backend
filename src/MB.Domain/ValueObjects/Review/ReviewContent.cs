using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Review;

[Owned]
public sealed record ReviewContent : ValueObject
{
    private ReviewContent() { }
    private ReviewContent(string value) => Value = value;

    public string Value { get; }

    public static Result<ReviewContent> Create(string? value)
    {
        if (value.MissingValue())
            return Result<ReviewContent>.Fail(DomainErrors.EmptyValue(nameof(ReviewContent)));
        return Result<ReviewContent>.Ok(new ReviewContent(value!.Trim()));
    }
}
