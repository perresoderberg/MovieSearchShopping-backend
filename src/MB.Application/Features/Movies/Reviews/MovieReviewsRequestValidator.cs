using FluentValidation;

namespace MB.Application.Features.Movies.Reviews;

public sealed class MovieReviewsRequestValidator : AbstractValidator<MovieReviewsRequest>
{
    public MovieReviewsRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
