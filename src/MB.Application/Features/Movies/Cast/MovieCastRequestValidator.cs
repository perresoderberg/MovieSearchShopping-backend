using FluentValidation;

namespace MB.Application.Features.Movies.Cast;

public sealed class MovieCastRequestValidator : AbstractValidator<MovieCastRequest>
{
    public MovieCastRequestValidator()
    {
        RuleFor(x => x.MovieId).GreaterThan(0);
    }
}
