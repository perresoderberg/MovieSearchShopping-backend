namespace MB.Application.Features.Auth.Payment;

public record CreateSwishPaymentResponse(
    string PaymentId,
    string Status,
    decimal Amount,
    string Currency,
    string QrCode,
    string Message
);
