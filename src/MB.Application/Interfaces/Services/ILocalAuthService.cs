using MB.Application.Features.Auth.Login;
using MB.Application.Features.Auth.Register;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface ILocalAuthService
{
    Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default);
    /// <summary>Validate refresh token, rotate it, return new access + refresh and user info. Returns failure (401) when refresh invalid.</summary>
    Task<Result<LoginResponse>> RefreshAsync(string refreshTokenPlain, string? userAgent = null, string? ipAddress = null, CancellationToken cancellationToken = default);
}
