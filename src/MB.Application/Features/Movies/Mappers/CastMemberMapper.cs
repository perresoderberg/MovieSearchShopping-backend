using MB.Application.Features.Movies.DTO;
using MB.Domain.Models;

namespace MB.Application.Features.Movies.Mappers;

public static class MovieCreditMapper
{
    private const double PopularityNormalizationDivisor = 10d;

    public static MovieCreditDto ToDto(MovieCreditModel member)
    {
        var rawPopularity = member.Popularity?.Value ?? 0d;
        var normalized = Math.Clamp(rawPopularity / PopularityNormalizationDivisor, 0d, 1d);

        return new MovieCreditDto(
            member.PersonId.Value,
            member.Gender,
            member.Name.Value,
            normalized,
            member.ProfilePath?.Value,
            member.Character?.Value,
            member.CreditId.Value.ToString(),
            member.Department);
    }
}
