namespace MB.Application.Features.Movies.List;

public sealed record GetAllMoviesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? SortBy = "Title",
    string SortDirection = "asc",
    string? Search = null);
