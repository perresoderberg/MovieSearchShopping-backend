using FluentValidation;

namespace MB.Application.Features.People.Images;

public sealed class PersonImagesRequestValidator : AbstractValidator<PersonImagesRequest>
{
    public PersonImagesRequestValidator()
    {
        RuleFor(x => x.PersonId).GreaterThan(0);
    }
}
