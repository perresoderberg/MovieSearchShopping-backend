using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Entities;

public sealed record class Person
{
    private Person()
    {
        Id = null!;
        Name = null!;
    }

    private Person(
        PersonId id,
        PersonName name,
        Gender gender,
        PopularityScore? popularity,
        ImagePath? profilePath)
    {
        Id = id;
        Name = name;
        Gender = gender;
        Popularity = popularity;
        ProfilePath = profilePath;
    }

    public PersonId Id { get; private set; }
    public PersonName Name { get; private set; }
    public Gender Gender { get; private set; }
    public PopularityScore? Popularity { get; private set; }
    public ImagePath? ProfilePath { get; private set; }

    public static Result<Person> Create(
        PersonId id,
        PersonName name,
        Gender gender,
        PopularityScore? popularity,
        ImagePath? profilePath)
    {
        if (id is null || name is null)
        {
            return Result<Person>.Fail(DomainErrors.NullValue(nameof(Person)));
        }

        return Result<Person>.Ok(new Person(id, name, gender, popularity, profilePath));
    }
}
