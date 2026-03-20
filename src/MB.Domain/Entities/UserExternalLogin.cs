using MB.Domain.Enums;
using MB.Domain.ValueObjects.User;

namespace MB.Domain.Entities;

/// <summary>
/// Links an external provider (Google, Microsoft, BankID) to a user.
/// One user can have multiple external logins (account linking).
/// </summary>
public sealed class UserExternalLogin
{
    private UserExternalLogin() { }

    internal UserExternalLogin(UserId userId, AuthProvider provider, string externalId)
    {
        UserId = userId;
        Provider = provider;
        ExternalId = externalId;
    }

    public UserId UserId { get; private set; } = default!;
    public User User { get; private set; } = null!;
    public AuthProvider Provider { get; private set; }
    public string ExternalId { get; private set; } = null!;
}
