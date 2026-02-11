using MB.Application.Features.Auth.External;
using MB.Domain.Enums;

namespace MB.Application.Interfaces.Identity;

public interface IExternalIdentityProvider
{
    AuthProvider Provider { get; }

    Task<ExternalUserInfo> ValidateAsync(string token, CancellationToken ct);
}
