namespace MB.Application.Features.Profile.GetCurrentUser;

public sealed record GetCurrentUserResponse(
    string UserId,
    string Email,
    string Name,
    bool IsLocalUser,
    IReadOnlyList<string> ExternalProviders,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);
