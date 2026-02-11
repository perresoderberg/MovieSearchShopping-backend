namespace MB.Infrastructure.Options;

public sealed class AuthCookieOptions
{
    public const string SectionName = "Auth:Cookies";

    public string AccessCookieName { get; init; } = "access_token";
    public string RefreshCookieName { get; init; } = "refresh_token";
    public bool Secure { get; init; } = true;
    /// <summary>SameSite cookie mode: None, Lax, or Strict. Config value as string.</summary>
    public string SameSite { get; init; } = "None";
    public string? Domain { get; init; }
    public string Path { get; init; } = "/";
}
