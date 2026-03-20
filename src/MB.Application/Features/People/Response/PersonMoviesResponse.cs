using MB.Application.Features.Movies.DTO;

namespace MB.Application.Features.People.Response;

public sealed record PersonMoviesResponse(IReadOnlyList<MovieDetailsDto> Movies);
