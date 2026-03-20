using System.Security.Cryptography;
using System.Text;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.User;
using MB.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MB.Infrastructure.Authentication;

public sealed class RefreshTokenService : IRefreshTokenService
{
    private readonly IApplicationDbContext _context;
    private readonly JwtOptions _jwtOptions;
    private const int TokenByteLength = 64;

    public RefreshTokenService(IApplicationDbContext context, IOptions<JwtOptions> jwtOptions)
    {
        _context = context;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<(string PlainToken, DateTime ExpiresAt)> CreateAsync(UserId userId, string? userAgent, string? ipAddress, CancellationToken ct = default)
    {
        var plainToken = GenerateRandomToken();
        var hash = HashToken(plainToken);
        var expiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshExpirationDays);
        var entity = RefreshToken.Create(userId, hash, expiresAt, Truncate(userAgent, 512), Truncate(ipAddress, 64));
        _context.RefreshTokens.Add(entity);
        await _context.SaveChangesAsync(ct);
        return (plainToken, expiresAt);
    }

    public async Task<UserId?> ValidateAndRevokeAsync(string plainToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(plainToken)) return null;
        var hash = HashToken(plainToken.Trim());
        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null && t.ExpiresAt > DateTime.UtcNow, ct);
        
        if (token is null)
            return null;

        token.Revoke();
        await _context.SaveChangesAsync(ct);

        return token.UserId;
    }

    public async Task<(UserId UserId, string PlainToken, DateTime ExpiresAt)?> RotateAsync(string oldPlainToken, string? userAgent, string? ipAddress, CancellationToken ct = default)
    {
        UserId? userId = await ValidateAndRevokeAsync(oldPlainToken, ct);
        
        if (userId is not { } validUser)
            return null;

        (string plainToken, DateTime expiresAt) = await CreateAsync(validUser, userAgent, ipAddress, ct);
        return (validUser, plainToken, expiresAt);
    }

    private static string GenerateRandomToken()
    {
        var bytes = new byte[TokenByteLength];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    private static string HashToken(string plainToken)
    {
        var bytes = Encoding.UTF8.GetBytes(plainToken);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (value is null) return null;
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
