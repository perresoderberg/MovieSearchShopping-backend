using MB.Application.Features.Auth.External;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IExternalAuthService
{
    Task<Result<ExternalLoginResponse>> ExternalLoginAsync(ExternalUserInfo info, string? userAgent = null, string? ipAddress = null, CancellationToken ct = default);
}
