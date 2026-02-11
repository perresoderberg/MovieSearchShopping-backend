using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Models;

public sealed record MovieCastMember(
    PersonId Id,
    Gender Gender,
    PersonName Name,
    PopularityScore? Popularity,
    ImagePath? ProfilePath,
    CharacterName? Character,
    CreditId CreditId,
    DepartmentType Department)
{
    public static Result<MovieCastMember> Create(
        PersonId id,
        Gender gender,
        PersonName name,
        PopularityScore? popularity,
        ImagePath? profilePath,
        CharacterName? character,
        CreditId creditId,
        DepartmentType department)
    {
        if (id is null || name is null || creditId is null)
        {
            return Result<MovieCastMember>.Fail(DomainErrors.NullValue(nameof(MovieCastMember)));
        }

        return Result<MovieCastMember>.Ok(new MovieCastMember(
            id,
            gender,
            name,
            popularity,
            profilePath,
            character,
            creditId,
            department));
    }
}
