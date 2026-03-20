using MB.Application.Features.People.DTO;
using MB.Domain.Entities;

namespace MB.Application.Features.People.Mappers;

public static class PersonDetailsMapper
{
    private const double PopularityNormalizationDivisor = 10d;

    public static PersonDetailsDto ToDto(Person member)
    {
        var rawPopularity = member.Popularity?.Value ?? 0d;
        var popularity = Math.Clamp(rawPopularity / PopularityNormalizationDivisor, 0d, 1d);

        return new PersonDetailsDto(
            member.Id.Value,
            member.Name.Value,
            member.Biography?.Value,
            member.Birthday?.Value.ToString("yyyy-MM-dd"),
            member.Deathday?.Value.ToString("yyyy-MM-dd"),
            member.Gender,
            Homepage: null,
            member.ImdbId?.Value,
            member.PlaceOfBirth?.Value,
            popularity,
            member.ProfilePath?.Value);

    }
}
