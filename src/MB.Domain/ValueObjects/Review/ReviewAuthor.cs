using MB.Domain.Common;
using MB.Extensions;
using Microsoft.EntityFrameworkCore;

namespace MB.Domain.ValueObjects.Review;

[Owned]
public sealed record ReviewAuthor : ValueObject
{
    private ReviewAuthor() { }
    private ReviewAuthor(string value) => Value = value;

    public string Value { get; }

    public static Result<ReviewAuthor> Create(string? value)
    {
        if (value.MissingValue())
            return Result<ReviewAuthor>.Fail(DomainErrors.EmptyValue(nameof(ReviewAuthor)));
        return Result<ReviewAuthor>.Ok(new ReviewAuthor(value!.Trim()));
    }
}
