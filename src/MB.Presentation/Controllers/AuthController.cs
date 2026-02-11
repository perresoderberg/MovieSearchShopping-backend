using Asp.Versioning;
using MB.Application.Features.Auth.External;
using MB.Application.Features.Auth.Login;
using MB.Application.Features.Auth.Register;
using MB.Application.Interfaces.Identity;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Enums;
using MB.Infrastructure.Options;
using MB.Presentation.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Principal;

namespace MB.Presentation.Controllers;

[ApiVersion("1.0")]
[Route("api/auth")]
public sealed class AuthController : ApiControllerBase
{
    private readonly ILocalAuthService _localAuthService;
    private readonly IExternalAuthService _externalAuthService;
    private readonly IExternalIdentityProviderFactory _providerFactory;
    private readonly IConfiguration _configuration;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly AuthCookieOptions _cookieOptions;
    private readonly JwtOptions _jwtOptions;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ILocalAuthService localAuthService,
        IExternalAuthService externalAuthService,
        IExternalIdentityProviderFactory providerFactory,
        IConfiguration configuration,
        IRefreshTokenService refreshTokenService,
        IOptions<AuthCookieOptions> cookieOptions,
        IOptions<JwtOptions> jwtOptions,
        ILogger<AuthController> logger)
    {
        _localAuthService = localAuthService;
        _externalAuthService = externalAuthService;
        _providerFactory = providerFactory;
        _configuration = configuration;
        _refreshTokenService = refreshTokenService;
        _cookieOptions = cookieOptions.Value;
        _jwtOptions = jwtOptions.Value;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<AuthController>(nameof(Register), "Request {@Request}", request);
        var userAgent = Request.Headers.UserAgent.FirstOrDefault();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _localAuthService.RegisterAsync(request, userAgent, ipAddress, cancellationToken);
        _logger.Info<AuthController>(nameof(Register), "Result success={IsSuccess}", result.IsSuccess);
        if (!result.IsSuccess) return HandleResult(result);
        var r = result.Value!;
        Response.SetAccessCookie(r.AccessToken, _cookieOptions, _jwtOptions.ExpirationMinutes);
        Response.SetRefreshCookie(r.RefreshTokenPlain, r.RefreshExpiresAt, _cookieOptions);
        return Ok(new { r.UserId, r.Email, r.Name });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<AuthController>(nameof(Login), "Request Email={Email}", request.Email);
        var userAgent = Request.Headers.UserAgent.FirstOrDefault();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _localAuthService.LoginAsync(request, userAgent, ipAddress, cancellationToken);
        _logger.Info<AuthController>(nameof(Login), "Result success={IsSuccess}", result.IsSuccess);
        if (!result.IsSuccess) return HandleResult(result);
        var r = result.Value!;
        Response.SetAccessCookie(r.AccessToken, _cookieOptions, _jwtOptions.ExpirationMinutes);
        Response.SetRefreshCookie(r.RefreshTokenPlain, r.RefreshExpiresAt, _cookieOptions);
        return Ok(new { r.UserId, r.Email, r.Name });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = Request.GetRefreshToken(_cookieOptions);
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await _refreshTokenService.ValidateAndRevokeAsync(refreshToken, cancellationToken);
        }
        Response.ClearAuthCookies(_cookieOptions);
        return Ok();
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.GetRefreshToken(_cookieOptions);
        if (string.IsNullOrWhiteSpace(refreshToken))
            return Unauthorized();
        var userAgent = Request.Headers.UserAgent.FirstOrDefault();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _localAuthService.RefreshAsync(refreshToken, userAgent, ipAddress, cancellationToken);
        if (!result.IsSuccess)
            return Unauthorized();
        var r = result.Value!;
        Response.SetAccessCookie(r.AccessToken, _cookieOptions, _jwtOptions.ExpirationMinutes);
        Response.SetRefreshCookie(r.RefreshTokenPlain, r.RefreshExpiresAt, _cookieOptions);
        return Ok(new { r.UserId, r.Email, r.Name });
    }

    // ---- Google OAuth ----
    [HttpGet("google/login")]
    public IActionResult GoogleLogin([FromQuery] string? redirectUri)
    {
        //var baseUrl = $"{Request.Scheme}://{Request.Host}";
        //var callback = $"{baseUrl}/api/auth/google/callback";
        //if (!string.IsNullOrEmpty(redirectUri))
        //    callback = redirectUri;


        var properties = new AuthenticationProperties { RedirectUri = "https://localhost:7068/api/auth/google/callback" };
        if (!string.IsNullOrEmpty(redirectUri))
            properties.Items["frontend_redirect"] = redirectUri;
        return Challenge(properties, "Google");
    }

    [HttpGet("google/callback")]
    public async Task<IActionResult> GoogleCallback(CancellationToken ct)
    {
        var authenticateResult = await HttpContext.AuthenticateAsync("Google");
        if (!authenticateResult.Succeeded)
            return Unauthorized();

        var info = ExtractExternalUserInfoFromPrincipal(authenticateResult.Principal!, AuthProvider.Google);
        if (info is null)
            return Unauthorized();
        
        
        // Handle login: create JWT, cookies, etc.
        await HandleExternalLoginAsync(info, ct);
                
        var frontendRedirect = Request.Query["redirect"].ToString();
        if (!string.IsNullOrEmpty(frontendRedirect))
            return Redirect(frontendRedirect);

        return Ok();
    }

    // ---- Microsoft OAuth ----
    [HttpGet("microsoft/login")]
    public IActionResult MicrosoftLogin()
    {
        var properties = new AuthenticationProperties { RedirectUri = "/api/auth/microsoft/callback" };
        return Challenge(properties, "Microsoft");
    }

    [HttpGet("microsoft/callback")]
    public async Task<IActionResult> MicrosoftCallback(CancellationToken ct)
    {
        var authenticateResult = await HttpContext.AuthenticateAsync("Microsoft");
        if (!authenticateResult.Succeeded)
            return Unauthorized();

        var info = ExtractExternalUserInfoFromPrincipal(authenticateResult.Principal!, AuthProvider.Microsoft);
        if (info is null)
            return Unauthorized();

        return await HandleExternalLoginAsync(info, ct);
    }

    //  BankID Login -> Identify user -> Create session + JWT
    [HttpPost("bankid/login")]
    public async Task<IActionResult> BankIdLogin(
        [FromBody] BankIdLoginRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.Token))
            return BadRequest("Missing BankID token.");

        var provider = _providerFactory.GetProvider(AuthProvider.BankId);

        ExternalUserInfo info;
        try
        {
            info = await provider.ValidateAsync(request.Token, ct);
        }
        catch (NotImplementedException)
        {
            return StatusCode(501, "BankID login is not yet implemented.");
        }

        return await HandleExternalLoginAsync(info, ct);
    }

    //   Sign -> Approve something -> Proof of signing(no login side-effects)
    [HttpPost("bankid/sign")]
    public async Task<IActionResult> BankIdSign(
    [FromBody] BankIdSignRequest request,
    CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.Token))
            return BadRequest("Missing BankID token.");

        var provider = _providerFactory.GetProvider(AuthProvider.BankId);

        ExternalUserInfo info;
        try
        {
            info = await provider.ValidateAsync(request.Token, ct);
        }
        catch (NotImplementedException)
        {
            return StatusCode(501, "BankID signing is not yet implemented.");
        }


        // Do NOT create auth cookies here.
        // This is a SIGN, not a LOGIN.
        var result = new BankIdSignResult(
            Subject: info.ExternalId,
            SignedAt: DateTime.UtcNow,
            Purpose: request.Purpose
        );

        _logger.Info<AuthController>(
            nameof(BankIdSign),
            "BankID sign completed for subject={Subject}, purpose={Purpose}",
            info.ExternalId,
            request.Purpose);

        return Ok(result);
    }


    private async Task<IActionResult> HandleExternalLoginAsync(ExternalUserInfo info, CancellationToken ct)
    {
        var userAgent = Request.Headers.UserAgent.FirstOrDefault();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _externalAuthService.ExternalLoginAsync(info, userAgent, ipAddress, ct);
        if (!result.IsSuccess)
            return Unauthorized();

        var r = result.Value!;
        Response.SetAccessCookie(r.AccessToken, _cookieOptions, _jwtOptions.ExpirationMinutes);
        Response.SetRefreshCookie(r.RefreshTokenPlain, r.RefreshExpiresAt, _cookieOptions);

        var frontendBase = _configuration["Auth:FrontendRedirectBase"];
        if (!string.IsNullOrEmpty(frontendBase))
            return Redirect($"{frontendBase.TrimEnd('/')}/auth/callback");

        return Ok(new { r.UserId, r.Email, r.Name });
    }

    /// <summary>
    /// Build ExternalUserInfo from already-verified OAuth callback claims (Controller extracted; no token validation here).
    /// </summary>
    private static ExternalUserInfo? ExtractExternalUserInfoFromPrincipal(ClaimsPrincipal principal, AuthProvider provider)
    {
        var sub = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? principal.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(sub))
            return null;

        var email = principal.FindFirst(ClaimTypes.Email)?.Value ?? principal.FindFirst("email")?.Value;
        var name = principal.FindFirst(ClaimTypes.Name)?.Value ?? principal.FindFirst("name")?.Value;
        var emailVerified = string.Equals(
            principal.FindFirst("email_verified")?.Value,
            "true",
            StringComparison.OrdinalIgnoreCase);

        return new ExternalUserInfo(provider, sub, email, name, emailVerified);
    }
}
