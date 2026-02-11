using MB.Domain.Enums;

namespace MB.Application.Features.Movies.Cast;

public sealed record CastMemberDto(
    int Id,
    Gender Gender,
    string Name,
    double Popularity,
    string? ProfilePath,
    string? Character,
    string CreditId);
