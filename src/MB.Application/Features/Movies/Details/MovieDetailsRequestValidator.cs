using FluentValidation;

namespace MB.Application.Features.Movies.Details;

public sealed class MovieDetailsRequestValidator : AbstractValidator<MovieDetailsRequest>
{
    public MovieDetailsRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
