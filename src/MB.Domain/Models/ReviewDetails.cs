using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.Review;

namespace MB.Domain.Models;

public sealed record ReviewDetails(ReviewId Id, ImagePath? AvatarPath, UrlValue Url)
{
    public static Result<ReviewDetails> Create(ReviewId id, ImagePath? avatarPath, UrlValue url)
    {
        if (id is null || url is null)
        {
            return Result<ReviewDetails>.Fail(DomainErrors.NullValue(nameof(ReviewDetails)));
        }

        return Result<ReviewDetails>.Ok(new ReviewDetails(id, avatarPath, url));
    }
}
