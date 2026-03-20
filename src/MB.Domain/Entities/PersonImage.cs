using MB.Domain.Common;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.PersonImage;

namespace MB.Domain.Entities;

public sealed record class PersonImage
{
    private PersonImage() { }

    private PersonImage(
                PersonId personId,
                string path,
                ImageSize size
            )
    {
        PersonId = personId;
        Path = path;
        Size = size;
    }
    public PersonId PersonId { get; private set; }
    public string Path { get; private set; }
    public ImageSize Size { get; private set; }


    public static Result<PersonImage> Create(
        PersonId personId,
        string path,
        ImageSize size)
    {
        if (string.IsNullOrWhiteSpace(path) || !path.StartsWith('/'))
            return Result<PersonImage>.Fail(
                DomainErrors.InvalidValue(nameof(Path)));

        return Result<PersonImage>.Ok(
            new PersonImage(personId, path.Trim(), size));
    }
}
