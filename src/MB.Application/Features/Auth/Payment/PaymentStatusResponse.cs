namespace MB.Application.Features.Auth.Payment;

public record PaymentStatusResponse(
    string PaymentId,
    string Status,
    decimal Amount,
    string Currency,
    DateTime CreatedAt,
    DateTime? CompletedAt
);
