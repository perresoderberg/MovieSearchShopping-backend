using MB.Application.Features.Profile.GetCurrentUser;
using MB.Domain.Common;
using MB.Domain.ValueObjects.User;

namespace MB.Application.Interfaces.Services;

public interface IProfileService
{
    Task<Result<GetCurrentUserResponse>> GetCurrentUserAsync(UserId userId, CancellationToken cancellationToken);
}
