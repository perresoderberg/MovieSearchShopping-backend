namespace MB.Application.Features.Movies.Reviews;

public sealed record MovieReviewsResponse(IReadOnlyList<MovieReviewDto> Reviews);
