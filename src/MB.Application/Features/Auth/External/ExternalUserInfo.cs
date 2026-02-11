using MB.Domain.Enums;

namespace MB.Application.Features.Auth.External;

/// <summary>
/// A Verified external identity from an external provider
/// </summary>
public sealed record ExternalUserInfo(
    AuthProvider Provider,
    string ExternalId,
    string? Email,
    string? Name,
    bool EmailVerified);
