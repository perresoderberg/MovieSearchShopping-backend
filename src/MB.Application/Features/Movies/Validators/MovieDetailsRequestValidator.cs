using FluentValidation;
using MB.Application.Features.Movies.Requests;

namespace MB.Application.Features.Movies.Validators;

public sealed class MovieDetailsRequestValidator : AbstractValidator<MovieDetailsRequest>
{
    public MovieDetailsRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
