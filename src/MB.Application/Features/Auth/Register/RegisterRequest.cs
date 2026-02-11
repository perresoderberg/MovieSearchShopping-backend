namespace MB.Application.Features.Auth.Register;

public sealed record RegisterRequest(
    string Email,
    string Name,
    string Password);
