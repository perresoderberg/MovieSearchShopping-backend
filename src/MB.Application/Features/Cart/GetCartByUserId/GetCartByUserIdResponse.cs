namespace MB.Application.Features.Cart.GetCartByUserId;

public sealed record GetCartByUserIdResponse(
    decimal Sum,
    int Count,
    IReadOnlyList<CartItemRowDto> Items);

public sealed record CartItemRowDto(
    int MovieId,
    string MovieTitle,
    decimal Price,
    string Currency,
    int Quantity);
