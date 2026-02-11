namespace MB.Application.Features.Reviews.ByMovie;

public sealed record GetReviewsByMovieRequest(
    int MovieId,
    int PageNumber = 1,
    int PageSize = 20,
    string? SortBy = "Rating",
    string SortDirection = "desc",
    string? Search = null);
