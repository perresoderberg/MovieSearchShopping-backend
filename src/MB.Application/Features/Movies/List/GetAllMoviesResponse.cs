using MB.Application.Features.Movies.Common;

namespace MB.Application.Features.Movies.List;

public sealed record GetAllMoviesResponse(IReadOnlyList<MovieDetailsDto> Movies);
