using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.User;

namespace MB.Domain.Entities;

public sealed class User
{
    private readonly List<UserExternalLogin> _externalLogins = [];

    private User()
    {
        Id = default!;
        Email = null!;
        Name = null!;
    }

    private User(
        UserId id,
        Email email,
        UserName name,
        PasswordHash? passwordHash,
        Gender? gender,
        string? phone,
        string? homeAddress)
    {
        Id = id;
        Email = email;
        Name = name;
        PasswordHash = passwordHash;
        Gender = gender;
        Phone = phone;
        HomeAddress = homeAddress;
        CreatedAt = DateTime.UtcNow;
    }

    public UserId Id { get; private set; }
    public Email Email { get; private set; }
    public UserName Name { get; private set; }
    /// <summary>Null for external-only users; required for local login.</summary>
    public PasswordHash? PasswordHash { get; private set; }
    public Gender? Gender { get; private set; }
    public string? Phone { get; private set; }
    public string? HomeAddress { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    public IReadOnlyCollection<UserExternalLogin> ExternalLogins => _externalLogins;

    public bool IsLocalUser => PasswordHash is not null;

    public static Result<User> CreateLocal(Email email, UserName name, PasswordHash passwordHash)
    {
        return Result<User>.Ok(new User(
            UserId.Create(),
            email,
            name,
            passwordHash,
            null,
            null,
            null));
    }

    public static Result<User> CreateExternal(Email email, UserName name)
    {
        return Result<User>.Ok(new User(
            UserId.Create(),
            email,
            name,
            null,
            null,
            null,
            null));
    }

    public void UpdateProfile(Gender? gender, string? phone, string? homeAddress)
    {
        Gender = gender;
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        HomeAddress = string.IsNullOrWhiteSpace(homeAddress) ? null : homeAddress.Trim();
    }

    public void AddExternalLogin(AuthProvider provider, string externalId)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new ArgumentException("ExternalId is required.", nameof(externalId));
        if (_externalLogins.Any(x => x.Provider == provider && x.ExternalId == externalId))
            return;
        _externalLogins.Add(new UserExternalLogin(Id, provider, externalId));
    }

    public bool HasExternalLogin(AuthProvider provider, string externalId) =>
        _externalLogins.Any(x => x.Provider == provider && x.ExternalId == externalId);

    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public void UpdateName(UserName name)
    {
        Name = name;
    }

    public void UpdatePasswordHash(PasswordHash passwordHash)
    {
        if (!IsLocalUser)
            throw new InvalidOperationException("Cannot set password for external-only user.");
        PasswordHash = passwordHash;
    }
}
