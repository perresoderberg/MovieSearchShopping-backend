namespace MB.Application.Features.Movies.Cast;

public sealed record MovieCastResponse(IReadOnlyList<CastMemberDto> Cast);
