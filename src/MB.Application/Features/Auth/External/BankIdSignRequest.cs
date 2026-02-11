namespace MB.Application.Features.Auth.External;

public sealed record BankIdSignRequest(
    string Token,
    string Purpose,
    IDictionary<string, string>? Context
);
