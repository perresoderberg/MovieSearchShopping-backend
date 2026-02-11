using MB.Domain.Models;

namespace MB.Application.Features.Movies.Cast;

public static class CastMemberMapper
{
    private const double PopularityNormalizationDivisor = 10d;

    public static CastMemberDto ToDto(MovieCastMember member)
    {
        var rawPopularity = member.Popularity?.Value ?? 0d;
        var normalized = Math.Clamp(rawPopularity / PopularityNormalizationDivisor, 0d, 1d);

        return new CastMemberDto(
            member.Id.Value,
            member.Gender,
            member.Name.Value,
            normalized,
            member.ProfilePath?.Value,
            member.Character?.Value,
            member.CreditId.Value);
    }
}
