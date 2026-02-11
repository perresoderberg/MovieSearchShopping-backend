using FluentValidation;

namespace MB.Application.Features.Reviews.Details;

public sealed class ReviewDetailsRequestValidator : AbstractValidator<ReviewDetailsRequest>
{
    public ReviewDetailsRequestValidator()
    {
        RuleFor(x => x.ReviewId).NotEmpty();
    }
}
