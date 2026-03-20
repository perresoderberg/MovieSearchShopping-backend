using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.PersonImage;
using MB.Domain.ValueObjects.Review;

namespace MB.Domain.Models;

public sealed record ReviewDetailsModel(ReviewId Id, ImagePath? AvatarPath, UrlValue Url)
{
    public static Result<ReviewDetailsModel> Create(ReviewId id, ImagePath? avatarPath, UrlValue url)
    {
        if (id == default || url is null)
        {
            return Result<ReviewDetailsModel>.Fail(DomainErrors.NullValue(nameof(ReviewDetailsModel)));
        }

        return Result<ReviewDetailsModel>.Ok(new ReviewDetailsModel(id, avatarPath, url));
    }
}
