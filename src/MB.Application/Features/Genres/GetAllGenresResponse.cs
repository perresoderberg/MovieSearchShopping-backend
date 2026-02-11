namespace MB.Application.Features.Genres;

public sealed record GetAllGenresResponse(IReadOnlyList<GenreDto> Genres);
