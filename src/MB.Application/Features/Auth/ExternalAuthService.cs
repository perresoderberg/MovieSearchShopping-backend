using MB.Application.Features.Auth.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Auth;

public sealed class ExternalAuthService : IExternalAuthService
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ILogger<ExternalAuthService> _logger;

    public ExternalAuthService(
        IApplicationDbContext context,
        IJwtTokenGenerator tokenGenerator,
        IRefreshTokenService refreshTokenService,
        ILogger<ExternalAuthService> logger)
    {
        _context = context;
        _tokenGenerator = tokenGenerator;
        _refreshTokenService = refreshTokenService;
        _logger = logger;
    }

    public async Task<Result<ExternalLoginResponse>> ExternalLoginAsync(ExternalUserInfo info, string? userAgent = null, string? ipAddress = null, CancellationToken ct = default)
    {
        _logger.Info<ExternalAuthService>(nameof(ExternalLoginAsync), "Provider={Provider} ExternalId={ExternalId}", info.Provider, info.ExternalId);

        var user = await FindByExternalId(info.Provider, info.ExternalId, ct)
            ?? await FindByEmailAndLinkIfAllowed(info, ct)
            ?? await CreateUser(info, ct);

        if (user is null)
            return Result<ExternalLoginResponse>.Fail(new Error("ExternalLoginFailed", "Could not find or create user"));

        LinkProviderIfMissing(user, info);
        user.UpdateLastLogin();
        await _context.SaveChangesAsync(ct);

        var accessToken = _tokenGenerator.GenerateToken(user);
        var (refreshPlain, refreshExpiresAt) = await _refreshTokenService.CreateAsync(user.Id, userAgent, ipAddress, ct);

        _logger.Info<ExternalAuthService>(nameof(ExternalLoginAsync), "Done UserId={UserId}", user.Id.Value);

        return Result<ExternalLoginResponse>.Ok(new ExternalLoginResponse(
            user.Id.Value.ToString(),
            user.Email.Value,
            user.Name.Value,
            accessToken,
            refreshPlain,
            refreshExpiresAt));
    }

    private async Task<User?> FindByExternalId(AuthProvider provider, string externalId, CancellationToken ct)
    {
        var login = await _context.UserExternalLogins
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Provider == provider && x.ExternalId == externalId, ct);
        return login?.User;
    }

    private async Task<User?> FindByEmailAndLinkIfAllowed(ExternalUserInfo info, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(info.Email))
            return null;

        bool canLinkByEmail = info.EmailVerified || info.Provider == AuthProvider.BankId;
        if (!canLinkByEmail)
            return null;

        var emailResult = Email.Create(info.Email);
        if (emailResult.IsFailure)
            return null;

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == emailResult.Value!.Value, ct);
        return user;
    }

    private async Task<User?> CreateUser(ExternalUserInfo info, CancellationToken ct)
    {
        var email = info.Email;
        if (string.IsNullOrWhiteSpace(email))
            email = $"{info.Provider}_{info.ExternalId}@external.placeholder";

        var emailResult = Email.Create(email);
        if (emailResult.IsFailure)
            return null;

        var existingByEmail = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == emailResult.Value!.Value, ct);
        if (existingByEmail is not null)
            return null;

        var name = !string.IsNullOrWhiteSpace(info.Name) ? info.Name : "User";
        var nameResult = UserName.Create(name);
        if (nameResult.IsFailure)
            nameResult = UserName.Create("User");

        var userResult = User.CreateExternal(emailResult.Value!, nameResult!.Value!);
        if (userResult.IsFailure)
            return null;

        var user = userResult.Value!;
        user.AddExternalLogin(info.Provider, info.ExternalId);
        _context.Users.Add(user);
        return user;
    }

    private void LinkProviderIfMissing(User user, ExternalUserInfo info)
    {
        if (user.HasExternalLogin(info.Provider, info.ExternalId))
            return;
        user.AddExternalLogin(info.Provider, info.ExternalId);
    }
}
