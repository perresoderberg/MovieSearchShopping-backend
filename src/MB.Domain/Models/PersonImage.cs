using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Models;

public sealed record PersonImage(PixelSizeHeight Height, PixelSizeWidth Width, ImagePath Path)
{
    public static Result<PersonImage> Create(PixelSizeHeight height, PixelSizeWidth width, ImagePath path)
    {
        if (height is null || width is null || path is null)
        {
            return Result<PersonImage>.Fail(DomainErrors.NullValue(nameof(PersonImage)));
        }

        return Result<PersonImage>.Ok(new PersonImage(height, width, path));
    }
}
