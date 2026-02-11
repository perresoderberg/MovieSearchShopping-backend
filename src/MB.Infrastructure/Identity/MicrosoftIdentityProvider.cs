using MB.Application.Features.Auth.External;
using MB.Application.Interfaces.Identity;
using MB.Domain.Enums;

namespace MB.Infrastructure.Identity;

/// <summary>
/// Validates Microsoft ID tokens (e.g. Azure AD / Entra ID).
/// For production, use Microsoft.IdentityModel.Protocols.OpenIdConnect or similar.
/// </summary>
public sealed class MicrosoftIdentityProvider : IExternalIdentityProvider
{
    public AuthProvider Provider => AuthProvider.Microsoft;

    public Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct)
    {
        // TODO: Integrate with Microsoft identity platform to validate the token.
        // For now, throw to indicate token validation must be implemented.
        throw new NotImplementedException(
            "Microsoft ID token validation is not yet implemented. " +
            "Use OAuth callback flow or implement validation with Microsoft.IdentityModel.");
    }
}
