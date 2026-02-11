using MB.Application.Features.Profile.GetCurrentUser;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Profile;

public sealed class ProfileService : IProfileService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(IApplicationDbContext context, ILogger<ProfileService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetCurrentUserResponse>> GetCurrentUserAsync(
        UserId userId,
        CancellationToken cancellationToken)
    {
        _logger.Info<ProfileService>(nameof(GetCurrentUserAsync), "Start UserId={UserId}", userId.Value);

        var user = await _context.Users
            .Include(u => u.ExternalLogins)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            _logger.Warning<ProfileService>(nameof(GetCurrentUserAsync), "User not found UserId={UserId}", userId.Value);
            return Result<GetCurrentUserResponse>.Fail(DomainErrors.NotFound("User not found"));
        }

        var externalProviders = user.ExternalLogins
            .Select(x => x.Provider.ToString())
            .ToList();

        var response = new GetCurrentUserResponse(
            user.Id.Value.ToString(),
            user.Email.Value,
            user.Name.Value,
            user.IsLocalUser,
            externalProviders,
            user.CreatedAt,
            user.LastLoginAt
        );

        _logger.Info<ProfileService>(nameof(GetCurrentUserAsync), "Done UserId={UserId}", userId.Value);
        return Result<GetCurrentUserResponse>.Ok(response);
    }
}
