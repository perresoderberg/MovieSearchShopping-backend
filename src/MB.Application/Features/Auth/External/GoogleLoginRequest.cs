namespace MB.Application.Features.Auth.External;

public sealed record GoogleLoginRequest(string ExternalId, string Email, string Name);
