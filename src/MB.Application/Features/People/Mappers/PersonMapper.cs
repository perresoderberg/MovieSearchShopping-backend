using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.Models;

namespace MB.Application.Features.People.Mappers;
public static class PersonMapper
{
    public static Person ToEntity(MovieCreditModel member)
    {
        var result = Person.Create(
            member.PersonId,
            member.Name,
            member.Gender,
            member.Popularity,
            member.ProfilePath,
            null,
            null,
            null,
            null,
            null,
            member.Department
        );

        if (result.IsFailure)
            throw new InvalidOperationException(result.Error.Message);

        return result.Value!;
    }
    public static DepartmentType MapDepartment(string? knownForDepartment, string? job)
    {
        if (!string.IsNullOrWhiteSpace(job))
        {
            return job.ToLowerInvariant() switch
            {
                "director" => DepartmentType.Directing,
                "producer" => DepartmentType.Production,
                "executive producer" => DepartmentType.Production,
                "writer" => DepartmentType.Writing,
                _ => DepartmentType.None
            };
        }

        if (!string.IsNullOrWhiteSpace(knownForDepartment))
        {
            return knownForDepartment.ToLowerInvariant() switch
            {
                "acting" => DepartmentType.Acting,
                "directing" => DepartmentType.Directing,
                "production" => DepartmentType.Production,
                "writing" => DepartmentType.Writing,
                _ => DepartmentType.None
            };
        }

        return DepartmentType.None;
    }
    public static Gender MapGender(int value)
    {
        return Enum.IsDefined(typeof(Gender), value)
            ? (Gender)value
            : Gender.Unknown;
    }
}
