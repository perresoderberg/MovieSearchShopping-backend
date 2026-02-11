using MB.Application.Features.Auth.Login;
using MB.Application.Features.Auth.Register;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Auth;

public sealed class LocalAuthService : ILocalAuthService
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly ILogger<LocalAuthService> _logger;

    public LocalAuthService(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IRefreshTokenService refreshTokenService,
        ILogger<LocalAuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _refreshTokenService = refreshTokenService;
        _logger = logger;
    }

    public async Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        using var _ = InvocationDepth.Begin();
        _logger.Info<LocalAuthService>(nameof(RegisterAsync), "Start Email={Email}", request.Email);

        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result<RegisterResponse>.Fail(emailResult.Error);

        var nameResult = UserName.Create(request.Name);
        if (nameResult.IsFailure)
            return Result<RegisterResponse>.Fail(nameResult.Error);

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == emailResult.Value!.Value, cancellationToken);

        if (existingUser is not null)
            return Result<RegisterResponse>.Fail(new Error("EmailTaken", "Email is already registered"));

        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var passwordHashResult = PasswordHash.Create(passwordHash);
        if (passwordHashResult.IsFailure)
            return Result<RegisterResponse>.Fail(passwordHashResult.Error);

        var userResult = User.CreateLocal(emailResult.Value!, nameResult.Value!, passwordHashResult.Value!);
        if (userResult.IsFailure)
            return Result<RegisterResponse>.Fail(userResult.Error);

        var user = userResult.Value!;
        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenGenerator.GenerateToken(user);
        var (refreshPlain, refreshExpiresAt) = await _refreshTokenService.CreateAsync(user.Id, userAgent, ipAddress, cancellationToken);

        _logger.Info<LocalAuthService>(nameof(RegisterAsync), "Done UserId={UserId}", user.Id.Value);

        return Result<RegisterResponse>.Ok(new RegisterResponse(
            user.Id.Value.ToString(),
            user.Email.Value,
            user.Name.Value,
            accessToken,
            refreshPlain,
            refreshExpiresAt));
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        _logger.Info<LocalAuthService>(nameof(LoginAsync), "Start Email={Email}", request.Email);

        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            return Result<LoginResponse>.Fail(emailResult.Error);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == emailResult.Value!.Value, cancellationToken);

        if (user is null || !user.IsLocalUser)
            return Result<LoginResponse>.Fail(new Error(ErrorCodes.Unauthorized, "Invalid email or password"));

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash!.Value))
            return Result<LoginResponse>.Fail(new Error(ErrorCodes.Unauthorized, "Invalid email or password"));

        user.UpdateLastLogin();
        await _context.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenGenerator.GenerateToken(user);
        var (refreshPlain, refreshExpiresAt) = await _refreshTokenService.CreateAsync(user.Id, userAgent, ipAddress, cancellationToken);

        _logger.Info<LocalAuthService>(nameof(LoginAsync), "Done UserId={UserId}", user.Id.Value);

        return Result<LoginResponse>.Ok(new LoginResponse(
            user.Id.Value.ToString(),
            user.Email.Value,
            user.Name.Value,
            accessToken,
            refreshPlain,
            refreshExpiresAt));
    }

    public async Task<Result<LoginResponse>> RefreshAsync(string refreshTokenPlain, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default)
    {
        var rotated = await _refreshTokenService.RotateAsync(refreshTokenPlain, userAgent, ipAddress, cancellationToken);
        if (rotated is null)
            return Result<LoginResponse>.Fail(new Error(ErrorCodes.Unauthorized, "Refresh token is invalid or expired"));

        var (userId, newRefreshPlain, newRefreshExpiresAt) = rotated.Value;
        var user = await _context.Users.FindAsync([userId.Value], cancellationToken);
        if (user is null)
            return Result<LoginResponse>.Fail(new Error("UserNotFound", "User no longer exists"));

        var accessToken = _tokenGenerator.GenerateToken(user);
        return Result<LoginResponse>.Ok(new LoginResponse(
            user.Id.Value.ToString(),
            user.Email.Value,
            user.Name.Value,
            accessToken,
            newRefreshPlain,
            newRefreshExpiresAt));
    }
}
