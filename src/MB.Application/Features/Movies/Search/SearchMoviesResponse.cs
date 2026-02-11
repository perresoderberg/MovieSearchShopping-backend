using MB.Application.Features.Movies.Common;

namespace MB.Application.Features.Movies.Search;

public sealed record SearchMoviesResponse(IReadOnlyList<MovieDetailsDto> Movies);
