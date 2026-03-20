using MB.Application.Features.Movies.DTO;

namespace MB.Application.Features.Movies.Response;

public sealed record GetAllMoviesResponse(
    IReadOnlyList<MovieDetailsDto> Movies,
    int TotalCount,
    int TotalPages);
