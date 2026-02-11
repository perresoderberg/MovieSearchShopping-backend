namespace MB.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    /// <summary>Access token lifetime. Use 10 for 10 minutes.</summary>
    public int ExpirationMinutes { get; init; } = 10;
    /// <summary>Refresh token lifetime in days. Use 5 for 5 days.</summary>
    public int RefreshExpirationDays { get; init; } = 5;
}
