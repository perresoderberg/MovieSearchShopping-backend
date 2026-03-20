using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.PersonImage;

namespace MB.Domain.Models;

public sealed record MovieCreditModel(
    PersonId PersonId,
    Gender Gender,
    PersonName Name,
    PopularityScore? Popularity,
    ImagePath? ProfilePath,
    CharacterName? Character,
    CreditId CreditId,
    DepartmentType Department
)
{
    public static Result<MovieCreditModel> Create(
        PersonId personId,
        Gender gender,
        PersonName name,
        PopularityScore? popularity,
        ImagePath? profilePath,
        CharacterName? character,
        CreditId creditId,
        DepartmentType department)
    {
        if (personId == default || name is null || creditId == default)
            return Result<MovieCreditModel>.Fail(
                DomainErrors.NullValue(nameof(MovieCreditModel)));

        return Result<MovieCreditModel>.Ok(
            new MovieCreditModel(
                personId,
                gender,
                name,
                popularity,
                profilePath,
                character,
                creditId,
                department));
    }
}