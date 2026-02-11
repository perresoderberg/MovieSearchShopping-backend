using MB.Application.Features.Cart.Common;

namespace MB.Application.Features.Cart.GetCart;

public sealed record GetCartResponse(
    IEnumerable<CartItemDto> Items,
    decimal Total
);
