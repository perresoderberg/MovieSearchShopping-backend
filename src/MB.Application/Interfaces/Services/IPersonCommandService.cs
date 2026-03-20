using MB.Domain.Common;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Interfaces.Services;

public interface IPersonCommandService
{
    Task<Result> SyncPersonDetailsAsync(PersonId personId, CancellationToken ct);
    Task SyncPersonImages(PersonId personId, List<PersonImageModel> images, CancellationToken ct);
    Task<Result<List<PersonImageModel>>> FetchAndPersistImagesAsync(PersonId personId, CancellationToken ct);

    Task<Result> DeleteAsync(int personId, CancellationToken ct);
}