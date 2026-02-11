using MB.Application.Features.Movies.Common;

namespace MB.Application.Features.People.Movies;

public sealed record PersonMoviesResponse(IReadOnlyList<MovieDetailsDto> Movies);
