namespace MB.Application.Features.Cart.AddToCart;

public sealed record AddToCartRequest(
    int MovieId,
    string MovieTitle,
    decimal Price,
    string Currency = "SEK",
    int Quantity = 1
);
