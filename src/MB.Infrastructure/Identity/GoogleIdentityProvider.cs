using Google.Apis.Auth;
using MB.Application.Features.Auth.External;
using MB.Application.Interfaces.Identity;
using MB.Domain.Enums;

namespace MB.Infrastructure.Identity;

public sealed class GoogleIdentityProvider : IExternalIdentityProvider
{
    public AuthProvider Provider => AuthProvider.Google;

    public async Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct)
    {
        var settings = new GoogleJsonWebSignature.ValidationSettings();
        var payload = await GoogleJsonWebSignature.ValidateAsync(token, settings);

        var emailVerified = payload.EmailVerified;
        return new ExternalUserInfo(
            AuthProvider.Google,
            payload.Subject,
            payload.Email,
            payload.Name,
            emailVerified);
    }
}
