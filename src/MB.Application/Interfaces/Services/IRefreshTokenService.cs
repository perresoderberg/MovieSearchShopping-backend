using MB.Domain.ValueObjects.User;

namespace MB.Application.Interfaces.Services;

public interface IRefreshTokenService
{
    /// <summary>Create a new refresh token for the user. Returns (plainToken, expiresAt).</summary>
    Task<(string PlainToken, DateTime ExpiresAt)> CreateAsync(UserId userId, string? userAgent, string? ipAddress, CancellationToken ct = default);

    /// <summary>Validate refresh token by hash, revoke it, and return userId if valid. Returns null if invalid/expired.</summary>
    Task<UserId?> ValidateAndRevokeAsync(string plainToken, CancellationToken ct = default);

    /// <summary>Rotate: validate and revoke old token, create new one. Returns (userId, newPlainToken, newExpiresAt) or null if old invalid.</summary>
    Task<(UserId UserId, string PlainToken, DateTime ExpiresAt)?> RotateAsync(string oldPlainToken, string? userAgent, string? ipAddress, CancellationToken ct = default);
}
