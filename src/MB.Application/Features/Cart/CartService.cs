using MB.Application.Features.Cart.AddToCart;
using MB.Application.Features.Cart.ClearCart;
using MB.Application.Features.Cart.Common;
using MB.Application.Features.Cart.GetCart;
using MB.Application.Features.Cart.GetCartByUserId;
using MB.Application.Features.Cart.MergeCart;
using MB.Application.Features.Cart.RemoveFromCart;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Cart;

public sealed class CartService : ICartService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CartService> _logger;

    public CartService(IApplicationDbContext context, ILogger<CartService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetCartByUserIdResponse>> GetCartByUserIdAsync(UserId userId, CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(GetCartByUserIdAsync), "Start UserId={UserId}", userId.Value);

        var items = await _context.CartItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        var sum = items.Sum(i => i.Price * i.Quantity);
        var count = items.Sum(i => i.Quantity);
        var rows = items.Select(i => new CartItemRowDto(
            i.MovieId.Value,
            i.MovieTitle,
            i.Price,
            i.Currency,
            i.Quantity)).ToList();

        var response = new GetCartByUserIdResponse(sum, count, rows);
        _logger.Info<CartService>(nameof(GetCartByUserIdAsync), "Done UserId={UserId} ItemCount={Count} Sum={Sum}", userId.Value, rows.Count, sum);
        return Result<GetCartByUserIdResponse>.Ok(response);
    }

    public async Task<Result<GetCartResponse>> GetCartAsync(UserId userId, CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(GetCartAsync), "Start UserId={UserId}", userId.Value);

        var items = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        var cartItemDtos = items.Select(i => new CartItemDto(
            i.MovieId.Value,
            i.MovieTitle,
            i.Price,
            i.Currency,
            i.Quantity,
            i.AddedAt
        )).ToList();

        var response = new GetCartResponse(
            cartItemDtos,
            items.Sum(i => i.Price * i.Quantity)
        );

        _logger.Info<CartService>(nameof(GetCartAsync), "Done UserId={UserId}, ItemCount={Count}", userId.Value, items.Count);
        return Result<GetCartResponse>.Ok(response);
    }

    public async Task<Result<GetCartResponse>> MergeCartAsync(UserId userId, MergeCartRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(MergeCartAsync), "Start UserId={UserId}, GuestItemCount={Count}", userId.Value, request.Items?.Count ?? 0);

        if (request.Items is null || request.Items.Count == 0)
        {
            return await GetCartAsync(userId, cancellationToken);
        }

        foreach (var guest in request.Items)
        {
            var movieIdResult = MovieId.Create(guest.MovieId);
            if (movieIdResult.IsFailure) continue;

            var existing = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.MovieId == movieIdResult.Value!, cancellationToken);

            if (existing is not null)
            {
                var newQty = Math.Min(99, existing.Quantity + guest.Quantity);
                existing.UpdateQuantity(newQty);
            }
            else
            {
                var createResult = CartItem.Create(userId, movieIdResult.Value!, guest.MovieTitle, guest.Price, guest.Currency, Math.Min(99, guest.Quantity));
                if (createResult.IsSuccess)
                    _context.CartItems.Add(createResult.Value!);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<Result<AddToCartResponse>> AddToCartAsync(
        UserId userId,
        AddToCartRequest request,
        CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(AddToCartAsync), "Start UserId={UserId}, MovieId={MovieId}", userId.Value, request.MovieId);

        var movieIdResult = MovieId.Create(request.MovieId);
        if (movieIdResult.IsFailure)
        {
            return Result<AddToCartResponse>.Fail(movieIdResult.Error);
        }

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.MovieId == movieIdResult.Value, cancellationToken);

        if (existingItem is not null)
        {
            var newQuantity = existingItem.Quantity + request.Quantity;
            if (newQuantity > 99)
            {
                return Result<AddToCartResponse>.Fail(DomainErrors.InvalidValue("Quantity cannot exceed 99"));
            }
            
            existingItem.UpdateQuantity(newQuantity);
            _logger.Debug<CartService>(nameof(AddToCartAsync), "Updated quantity for MovieId={MovieId}, NewQuantity={Quantity}", 
                request.MovieId, newQuantity);
        }
        else
        {
            var cartItemResult = CartItem.Create(userId, movieIdResult.Value!, request.MovieTitle, request.Price, request.Currency, request.Quantity);
            if (cartItemResult.IsFailure)
            {
                return Result<AddToCartResponse>.Fail(cartItemResult.Error);
            }

            _context.CartItems.Add(cartItemResult.Value!);
            _logger.Debug<CartService>(nameof(AddToCartAsync), "Added new item MovieId={MovieId}, Quantity={Quantity}", 
                request.MovieId, request.Quantity);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var message = $"Item ({request.MovieTitle}) added to cart";
        _logger.Info<CartService>(nameof(AddToCartAsync), "Done UserId={UserId}, MovieId={MovieId}", userId.Value, request.MovieId);
        
        return Result<AddToCartResponse>.Ok(new AddToCartResponse(message));
    }

    public async Task<Result<RemoveFromCartResponse>> RemoveFromCartAsync(
        UserId userId,
        RemoveFromCartRequest request,
        CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(RemoveFromCartAsync), "Start UserId={UserId}, MovieId={MovieId}", userId.Value, request.MovieId);

        var movieIdResult = MovieId.Create(request.MovieId);
        if (movieIdResult.IsFailure)
        {
            return Result<RemoveFromCartResponse>.Fail(movieIdResult.Error);
        }

        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.MovieId == movieIdResult.Value, cancellationToken);

        if (item is null)
        {
            return Result<RemoveFromCartResponse>.Fail(DomainErrors.NotFound("Cart item not found"));
        }

        var movieTitle = item.MovieTitle;
        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);

        var message = $"Item ({movieTitle}) removed from cart";
        _logger.Info<CartService>(nameof(RemoveFromCartAsync), "Done UserId={UserId}, MovieId={MovieId}", userId.Value, request.MovieId);
        
        return Result<RemoveFromCartResponse>.Ok(new RemoveFromCartResponse(message));
    }

    public async Task<Result<ClearCartResponse>> ClearCartAsync(UserId userId, CancellationToken cancellationToken)
    {
        _logger.Info<CartService>(nameof(ClearCartAsync), "Start UserId={UserId}", userId.Value);

        var items = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync(cancellationToken);

        var itemCount = items.Count;
        
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync(cancellationToken);

        var message = itemCount == 1 
            ? $"Cart cleared ({itemCount} item removed)" 
            : $"Cart cleared ({itemCount} items removed)";
        
        _logger.Info<CartService>(nameof(ClearCartAsync), "Done UserId={UserId}, ItemsCleared={Count}", userId.Value, itemCount);
        
        return Result<ClearCartResponse>.Ok(new ClearCartResponse(message, itemCount));
    }
}
