using MB.Application.Features.Cart.AddToCart;
using MB.Application.Features.Cart.ClearCart;
using MB.Application.Features.Cart.GetCart;
using MB.Application.Features.Cart.GetCartByUserId;
using MB.Application.Features.Cart.MergeCart;
using MB.Application.Features.Cart.RemoveFromCart;
using MB.Domain.Common;
using MB.Domain.ValueObjects.User;

namespace MB.Application.Interfaces.Services;

public interface ICartService
{
    Task<Result<GetCartResponse>> GetCartAsync(UserId userId, CancellationToken ct);
    Task<Result<GetCartByUserIdResponse>> GetCartByUserIdAsync(UserId userId, CancellationToken ct);
    Task<Result<GetCartResponse>> MergeCartAsync(UserId userId, MergeCartRequest request, CancellationToken ct);
    Task<Result<AddToCartResponse>> AddToCartAsync(UserId userId, AddToCartRequest request, CancellationToken ct);
    Task<Result<RemoveFromCartResponse>> RemoveFromCartAsync(UserId userId, RemoveFromCartRequest request, CancellationToken ct);
    Task<Result<ClearCartResponse>> ClearCartAsync(UserId userId, CancellationToken ct);
}
