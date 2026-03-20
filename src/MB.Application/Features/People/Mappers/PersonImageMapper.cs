using MB.Application.Features.People.DTO;
using MB.Domain.Entities;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Features.People.Mappers;

public static class PersonImageMapper
{
    public static PersonImage ToEntity(PersonId personId, PersonImageModel model)
    {
        return PersonImage.Create(
            personId,
            model.Path.Value,
            model.Size
        ).Value!;
    }

    public static PersonImageDto ToDto(PersonImage image) =>
        new(
            image.Size.Width,
            image.Size.Height,
            image.Path);

    public static PersonImageDto ToDto(PersonImageModel image) =>
        new(
            image.Size.Width,
            image.Size.Height,
            image.Path.Value);
}