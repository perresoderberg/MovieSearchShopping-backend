namespace MB.Application.Features.Movies.DTO;

public sealed record MovieReviewDto(
    string Id,
    string Author,
    decimal? Rating,
    string Content);
