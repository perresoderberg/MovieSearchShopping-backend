using FluentValidation;
using MB.Application.Features.People.Requests;

namespace MB.Application.Features.People.Validators;

public sealed class PersonImagesRequestValidator : AbstractValidator<PersonImagesRequest>
{
    public PersonImagesRequestValidator()
    {
        RuleFor(x => x.PersonId).GreaterThan(0);
    }
}
