using FluentValidation;
using MB.Application.Features.People.Requests;

namespace MB.Application.Features.People.Validators;

public sealed class PersonMoviesRequestValidator : AbstractValidator<PersonMoviesRequest>
{
    public PersonMoviesRequestValidator()
    {
        RuleFor(x => x.PersonId).GreaterThan(0);
    }
}
