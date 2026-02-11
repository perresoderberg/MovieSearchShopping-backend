using MB.Application.Features.People.Images;
using MB.Domain.Common;

namespace MB.Application.Interfaces.Services;

public interface IPersonImagesService
{
    Task<Result<PersonImagesResponse>> GetImagesAsync(PersonImagesRequest request, CancellationToken cancellationToken);
}
