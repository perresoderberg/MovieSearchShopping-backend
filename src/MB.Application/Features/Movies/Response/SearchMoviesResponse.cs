using MB.Application.Features.Movies.DTO;

namespace MB.Application.Features.Movies.Response;

public sealed record SearchMoviesResponse(IReadOnlyList<MovieDetailsDto> Movies);
