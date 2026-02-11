using FluentValidation;

namespace MB.Application.Features.People.Movies;

public sealed class PersonMoviesRequestValidator : AbstractValidator<PersonMoviesRequest>
{
    public PersonMoviesRequestValidator()
    {
        RuleFor(x => x.PersonId).GreaterThan(0);
    }
}
