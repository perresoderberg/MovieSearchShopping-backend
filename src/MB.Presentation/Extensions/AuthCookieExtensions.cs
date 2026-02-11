using MB.Infrastructure.Options;

namespace MB.Presentation.Extensions;

public static class AuthCookieExtensions
{
    private static SameSiteMode ParseSameSite(string? value) =>
        string.Equals(value, "Strict", StringComparison.OrdinalIgnoreCase) ? SameSiteMode.Strict
        : string.Equals(value, "None", StringComparison.OrdinalIgnoreCase) ? SameSiteMode.None
        : SameSiteMode.Lax;

    public static void SetAccessCookie(this HttpResponse response, string token, AuthCookieOptions cookieOptions, int accessTokenMinutes)
    {
        response.Cookies.Append(cookieOptions.AccessCookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = cookieOptions.Secure,
            SameSite = ParseSameSite(cookieOptions.SameSite),
            Path = cookieOptions.Path,
            Domain = cookieOptions.Domain,
            MaxAge = TimeSpan.FromMinutes(accessTokenMinutes)
        });
    }

    public static void SetRefreshCookie(this HttpResponse response, string token, DateTime expiresAt, AuthCookieOptions options)
    {
        response.Cookies.Append(options.RefreshCookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = options.Secure,
            SameSite = ParseSameSite(options.SameSite),
            Path = options.Path,
            Domain = options.Domain,
            Expires = expiresAt
        });
    }

    public static void ClearAuthCookies(this HttpResponse response, AuthCookieOptions options)
    {
        response.Cookies.Delete(options.AccessCookieName, new CookieOptions { Path = options.Path, Domain = options.Domain });
        response.Cookies.Delete(options.RefreshCookieName, new CookieOptions { Path = options.Path, Domain = options.Domain });
    }

    public static string? GetRefreshToken(this HttpRequest request, AuthCookieOptions options) =>
        request.Cookies.TryGetValue(options.RefreshCookieName, out var v) ? v : null;
}
