using MB.Domain.Common;

namespace MB.Domain.ValueObjects.PersonImage;

public sealed record ImageSize(int Width, int Height)
{
    public static Result<ImageSize> Create(int width, int height)
    {
        if (width <= 0 || height <= 0)
            return Result<ImageSize>.Fail(
                DomainErrors.OutOfRange(nameof(ImageSize)));

        return Result<ImageSize>.Ok(new ImageSize(width, height));
    }
}
