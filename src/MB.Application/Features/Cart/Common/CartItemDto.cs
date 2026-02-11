namespace MB.Application.Features.Cart.Common;

public sealed record CartItemDto(
    int MovieId,
    string MovieTitle,
    decimal Price,
    string Currency,
    int Quantity,
    DateTime AddedAt
);
