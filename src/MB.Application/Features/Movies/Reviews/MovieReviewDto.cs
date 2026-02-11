namespace MB.Application.Features.Movies.Reviews;

public sealed record MovieReviewDto(
    string Id,
    string Author,
    decimal? Rating,
    string Content);
