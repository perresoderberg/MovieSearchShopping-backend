using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.PersonImage;

namespace MB.Domain.Entities;

public sealed record class Person
{
    private Person()
    {
        Id = default!;
        Name = null!;
    }

    private Person(
        PersonId id,
        PersonName name,
        Gender gender,
        PopularityScore? popularity,
        ImagePath? profilePath,
        Biography? biography,
        Birthday? birthday,
        Deathday? deathday,
        ImdbId? imdbId,
        PlaceOfBirth? placeOfBirth,
        DepartmentType? departmentType
        )
    {
        Id = id;
        Name = name;
        Gender = gender;
        Popularity = popularity;
        ProfilePath = profilePath;
        Biography = biography;
        Birthday = birthday;
        Deathday = deathday;
        ImdbId = imdbId;
        PlaceOfBirth = placeOfBirth;
        Department = departmentType;
    }

    public PersonId Id { get; private set; }
    public PersonName Name { get; private set; }
    public Gender Gender { get; private set; }
    public PopularityScore? Popularity { get; private set; }
    public ImagePath? ProfilePath { get; private set; }
    public Biography? Biography { get; private set; }
    public Birthday? Birthday { get; private set; }
    public Deathday? Deathday { get; private set; }
    public ImdbId? ImdbId { get; private set; }
    public PlaceOfBirth? PlaceOfBirth { get; private set; }
    public DepartmentType? Department { get; private set; }
    public byte[] RowVersion { get; private set; } = default!;

    public static Result<Person> Create(
        PersonId id,
        PersonName name,
        Gender gender,
        PopularityScore? popularity,
        ImagePath? profilePath,
        Biography? biography,
        Birthday? birthday,
        Deathday? deathday,
        ImdbId? imdbId,
        PlaceOfBirth? placeOfBirth,
        DepartmentType? department)
    {
        if (id == default || name is null)
        {
            return Result<Person>.Fail(DomainErrors.NullValue(nameof(Person)));
        }

        return Result<Person>.Ok(new Person(id, name, gender, popularity, profilePath, biography, birthday, deathday, imdbId, placeOfBirth, department));
    }
    public void UpdateFrom(Person other)
    {
        if (other.Id != Id) return;
        Name = other.Name;
        Gender = other.Gender;
        Popularity = other.Popularity;
        ProfilePath = other.ProfilePath;
        Biography = other.Biography;
        Birthday = other.Birthday;
        Deathday = other.Deathday;
        ImdbId = other.ImdbId;
        PlaceOfBirth = other.PlaceOfBirth;
        Department = other.Department;
    }
}
