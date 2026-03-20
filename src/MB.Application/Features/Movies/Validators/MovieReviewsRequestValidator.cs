using FluentValidation;
using MB.Application.Features.Movies.Requests;

namespace MB.Application.Features.Movies.Validators;

public sealed class MovieReviewsRequestValidator : AbstractValidator<MovieReviewsRequest>
{
    public MovieReviewsRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
