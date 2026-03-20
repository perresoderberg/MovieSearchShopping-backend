using System.Security.Claims;
using Asp.Versioning;
using MB.Application.Features.Cart.AddToCart;
using MB.Application.Features.Cart.MergeCart;
using MB.Application.Features.Cart.RemoveFromCart;
using MB.Application.Interfaces.Services;
using MB.Domain.ValueObjects.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/cart")]
public sealed class CartController : ApiControllerBase
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    [HttpGet("users/{userid:guid}")]
    [Authorize]
    public async Task<IActionResult> GetCartByUserId([FromRoute] Guid userid, CancellationToken cancellationToken)
    {
        var userIdResult = UserId.Create(userid);
        if (userIdResult.IsFailure)
            return BadRequest(userIdResult.Error);

        var result = await _cartService.GetCartByUserIdAsync(userIdResult.Value!, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is not { } validUser)
            return Unauthorized();

        var result = await _cartService.GetCartAsync(validUser, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("merge")]
    [Authorize]
    public async Task<IActionResult> MergeCart([FromBody] MergeCartRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is not { } validUser)
            return Unauthorized();

        var result = await _cartService.MergeCartAsync(validUser, request ?? new MergeCartRequest([]), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("items")]
    [Authorize]
    public async Task<IActionResult> AddItem([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is not { } validUser)
        {
            return Unauthorized();
        }

        var result = await _cartService.AddToCartAsync(validUser, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpDelete("items/{movieId:int}")]
    [Authorize]
    public async Task<IActionResult> RemoveItem(int movieId, CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is not { } validUser)
        {
            return Unauthorized();
        }
        var request = new RemoveFromCartRequest(movieId);
        var result = await _cartService.RemoveFromCartAsync(validUser, request, cancellationToken);
        if (result.IsFailure)
            return result.Error.Message.Contains("not found", StringComparison.OrdinalIgnoreCase) ? NotFound(result.Error) : BadRequest(result.Error);
        return Ok(result.Value);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is not { } validUser)
        {
            return Unauthorized();
        }

        var result = await _cartService.ClearCartAsync(validUser, cancellationToken);
        
        return result.IsSuccess 
            ? Ok(result.Value) 
            : BadRequest(result.Error);
    }

    private UserId? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if(userIdClaim is not { } validObject || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }

        var result = UserId.Create(userId);
        return result.IsSuccess ? result.Value : null;
    }
}
