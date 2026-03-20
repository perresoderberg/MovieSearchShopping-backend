using FluentValidation;
using MB.Application.Features.Movies.Requests;

namespace MB.Application.Features.Movies.Validators;

public sealed class SearchMoviesRequestValidator : AbstractValidator<SearchMoviesRequest>
{
    public SearchMoviesRequestValidator()
    {
        RuleFor(x => x.Year)
            .GreaterThan(1800)
            .When(x => x.Year.HasValue);

        RuleFor(x => x.VoteAverageGte)
            .InclusiveBetween(0, 10)
            .When(x => x.VoteAverageGte.HasValue);

        RuleFor(x => x.VoteAverageLte)
            .InclusiveBetween(0, 10)
            .When(x => x.VoteAverageLte.HasValue);

        RuleFor(x => x.VoteCountGte)
            .InclusiveBetween(0, 1_000_000)
            .When(x => x.VoteCountGte.HasValue);

        RuleFor(x => x.VoteCountLte)
            .InclusiveBetween(0, 1_000_000)
            .When(x => x.VoteCountLte.HasValue);

        RuleFor(x => x)
            .Must(x => !x.ReleaseDateGte.HasValue || !x.ReleaseDateLte.HasValue || x.ReleaseDateGte <= x.ReleaseDateLte)
            .WithMessage("ReleaseDateGte must be before or equal to ReleaseDateLte.");

        RuleForEach(x => x.WithCast)
            .GreaterThan(0)
            .When(x => x.WithCast is not null);
    }
}
