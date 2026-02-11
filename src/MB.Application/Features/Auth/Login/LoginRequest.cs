namespace MB.Application.Features.Auth.Login;

public sealed record LoginRequest(
    string Email,
    string Password);
