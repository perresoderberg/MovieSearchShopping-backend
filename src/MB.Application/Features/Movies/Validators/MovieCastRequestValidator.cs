using FluentValidation;
using MB.Application.Features.Movies.Requests;

namespace MB.Application.Features.Movies.Validators;

public sealed class MovieCastRequestValidator : AbstractValidator<MovieCastRequest>
{
    public MovieCastRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
