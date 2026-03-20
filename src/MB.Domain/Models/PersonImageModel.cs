using MB.Domain.Common;
using MB.Domain.ValueObjects.PersonImage;

namespace MB.Domain.Models;

public sealed record PersonImageModel(ImageSize Size, ImagePath Path)
{
    public static Result<PersonImageModel> Create(ImageSize size, ImagePath path)
    {
        if (size is null || path is null)
        {
            return Result<PersonImageModel>.Fail(DomainErrors.NullValue(nameof(PersonImageModel)));
        }

        return Result<PersonImageModel>.Ok(new PersonImageModel(size, path));
    }
}
