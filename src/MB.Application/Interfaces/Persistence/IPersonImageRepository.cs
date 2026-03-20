using MB.Domain.Entities;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Interfaces.Persistence;

public interface IPersonImageRepository
{
    Task<bool> ExistsForPerson(PersonId personId, CancellationToken ct);

    Task UpsertImageAsync(PersonImage image, CancellationToken ct); 
    Task<List<PersonImage>> GetImagesForPersonAsync(PersonId personId, CancellationToken ct);
}
