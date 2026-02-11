using MB.Application.Features.Auth.External;
using MB.Application.Interfaces.Identity;
using MB.Domain.Enums;

namespace MB.Infrastructure.Identity;

/// <summary>
/// Validates BankID completion token / user identity.
/// BankID is identity-level so email linking is always allowed when email is present.
/// </summary>
public sealed class BankIdIdentityProvider : IExternalIdentityProvider
{
    public AuthProvider Provider => AuthProvider.BankId;

    public Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct)
    {
        // TODO: Integrate with BankID API (test or production) to validate completion and get user info.
        // For now, throw to indicate token validation must be implemented.
        throw new NotImplementedException(
            "BankID token validation is not yet implemented. " +
            "Use BankID completion flow and pass verified user info to ExternalLoginAsync.");
    }
}
