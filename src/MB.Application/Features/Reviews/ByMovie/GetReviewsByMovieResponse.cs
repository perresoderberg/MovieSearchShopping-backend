namespace MB.Application.Features.Reviews.ByMovie;

public sealed record GetReviewsByMovieResponse(
    int TotalCount,
    IReadOnlyList<ReviewListItemDto> Items);

public sealed record ReviewListItemDto(
    string Id,
    int MovieId,
    string Author,
    decimal? Rating,
    string Content);
