using FluentValidation;

namespace MB.Application.Features.Cart.AddToCart;

public sealed class AddToCartRequestValidator : AbstractValidator<AddToCartRequest>
{
    public AddToCartRequestValidator()
    {
        RuleFor(x => x.MovieId)
            .GreaterThan(0)
            .WithMessage("MovieId must be greater than 0");

        RuleFor(x => x.MovieTitle)
            .NotEmpty()
            .WithMessage("MovieTitle is required")
            .MaximumLength(500)
            .WithMessage("MovieTitle must not exceed 500 characters");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be greater than or equal to 0");

        RuleFor(x => x.Quantity)
            .InclusiveBetween(1, 99)
            .WithMessage("Quantity must be between 1 and 99");
    }
}
