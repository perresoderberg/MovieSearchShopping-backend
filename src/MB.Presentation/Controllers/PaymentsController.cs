using System.Security.Claims;
using Asp.Versioning;
using MB.Application.Features.Auth.Payment;
using MB.Application.Interfaces.Services;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/payments")]
[Authorize]
public sealed class PaymentsController : ApiControllerBase
{
    private static readonly Dictionary<string, PaymentIntent> _paymentIntents = new();
    private readonly ILogger<PaymentsController> _logger;
    private readonly IDateTimeProvider _dateTimeProvider;

    public PaymentsController(ILogger<PaymentsController> logger, IDateTimeProvider dateTimeProvider)
    {
        _logger = logger;
        _dateTimeProvider = dateTimeProvider;
    }

    [HttpPost("swish/intent")]
    public IActionResult CreateSwishPayment([FromBody] CreateSwishPaymentRequest request)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var paymentId = Guid.NewGuid().ToString("N");
        var intent = new PaymentIntent
        {
            PaymentId = paymentId,
            UserId = userId.Value.ToString(),
            Amount = request.Amount,
            Currency = "SEK",
            Method = "swish",
            Status = PaymentStatus.Pending,
            CreatedAt = _dateTimeProvider.UtcNow,
            PhoneNumber = request.PhoneNumber
        };

        _paymentIntents[paymentId] = intent;

        _logger.LogInformation("Created Swish payment intent {PaymentId} for user {UserId}, amount {Amount} SEK",
            paymentId, userId.Value, request.Amount);

        var response = new CreateSwishPaymentResponse(
            paymentId,
            intent.Status.ToString().ToLowerInvariant(),
            intent.Amount,
            intent.Currency,
            $"https://demo-swish-qr.example.com/{paymentId}",
            "DEMO: Scan QR or use Swish app. Payment will auto-complete in 5 seconds (demo mode)."
        );

        return Ok(response);
    }

    [HttpGet("swish/{paymentId}")]
    public IActionResult GetSwishPaymentStatus(string paymentId)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        if (!_paymentIntents.TryGetValue(paymentId, out var intent))
        {
            return NotFound();
        }

        if (intent.UserId != userId.Value.ToString())
        {
            return Forbid();
        }

        // DEMO: Auto-complete payment after 5 seconds
        var elapsedSeconds = (_dateTimeProvider.UtcNow - intent.CreatedAt).TotalSeconds;
        if (intent.Status == PaymentStatus.Pending && elapsedSeconds > 5)
        {
            intent.Status = PaymentStatus.Completed;
            intent.CompletedAt = _dateTimeProvider.UtcNow;
            _logger.LogInformation("Swish payment {PaymentId} auto-completed (demo)", paymentId);
        }

        var response = new PaymentStatusResponse(
            intent.PaymentId,
            intent.Status.ToString().ToLowerInvariant(),
            intent.Amount,
            intent.Currency,
            intent.CreatedAt,
            intent.CompletedAt
        );

        return Ok(response);
    }

    private UserId? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }

        var result = UserId.Create(userId);
        return result.IsSuccess ? result.Value : null;
    }
}


