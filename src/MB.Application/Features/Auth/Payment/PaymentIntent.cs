using MB.Domain.Enums;

namespace MB.Application.Features.Auth.Payment;

public class PaymentIntent
{
    public string PaymentId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SSN { get; set; }
}
