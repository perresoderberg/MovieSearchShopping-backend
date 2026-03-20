using MB.Domain.ValueObjects.User;

namespace MB.Domain.Entities;

public sealed class RefreshToken
{
    private RefreshToken() { }

    internal RefreshToken(
        Guid id,
        UserId userId,
        string tokenHash,
        DateTime expiresAt,
        DateTime createdAt,
        string? userAgent,
        string? ipAddress)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        RevokedAt = null;
        CreatedAt = createdAt;
        UserAgent = userAgent;
        IpAddress = ipAddress;
    }

    public Guid Id { get; private set; }
    public UserId UserId { get; private set; } = default!;
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? UserAgent { get; private set; }
    public string? IpAddress { get; private set; }

    public bool IsValid => RevokedAt is null && DateTime.UtcNow < ExpiresAt;

    public void Revoke()
    {
        if (RevokedAt is null)
            RevokedAt = DateTime.UtcNow;
    }

    public static RefreshToken Create(
        UserId userId,
        string tokenHash,
        DateTime expiresAt,
        string? userAgent,
        string? ipAddress)
    {
        return new RefreshToken(
            Guid.NewGuid(),
            userId,
            tokenHash,
            expiresAt,
            DateTime.UtcNow,
            userAgent,
            ipAddress);
    }
}
