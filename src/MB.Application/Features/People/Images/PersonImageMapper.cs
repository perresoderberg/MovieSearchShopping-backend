using MB.Domain.Models;

namespace MB.Application.Features.People.Images;

public static class PersonImageMapper
{
    public static PersonImageDto ToDto(PersonImage image) =>
        new(
            image.Height.Value,
            image.Width.Value,
            image.Path.Value);
}
