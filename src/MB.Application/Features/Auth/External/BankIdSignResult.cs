namespace MB.Application.Features.Auth.External;

public sealed record BankIdSignResult(
    string Subject,
    DateTime SignedAt,
    string Purpose
);