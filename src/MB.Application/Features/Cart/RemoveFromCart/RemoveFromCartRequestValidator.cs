using FluentValidation;

namespace MB.Application.Features.Cart.RemoveFromCart;

public sealed class RemoveFromCartRequestValidator : AbstractValidator<RemoveFromCartRequest>
{
    public RemoveFromCartRequestValidator()
    {
        RuleFor(x => x.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0");
    }
}
