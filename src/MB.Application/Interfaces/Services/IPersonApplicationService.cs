using MB.Application.Features.People.Requests;
using MB.Application.Features.People.Response;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IPersonApplicationService
{
    Task<Result<PersonDetailsResponse>> GetDetailsAsync(PersonDetailsRequest query, CancellationToken ct);
    Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest query, CancellationToken ct);
}
