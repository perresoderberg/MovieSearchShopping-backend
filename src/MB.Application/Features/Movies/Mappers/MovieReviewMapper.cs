using MB.Application.Features.Movies.DTO;
using MB.Domain.Entities;

namespace MB.Application.Features.Movies.Mappers;

public static class MovieReviewMapper
{
    public static MovieReviewDto ToDto(MovieReview review) =>
        new(
            review.Id.Value,
            review.Author.Value,
            review.Rating?.Value,
            review.Content.Value);
}
