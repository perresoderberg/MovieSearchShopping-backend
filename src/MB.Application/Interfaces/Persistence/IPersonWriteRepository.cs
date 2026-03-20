using MB.Domain.Entities;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Interfaces.Persistence;

public interface IPersonWriteRepository
{
    Task UpsertPersonAsync(Person person, CancellationToken ct);
    Task InsertPersonPlaceholderAsync(PersonId personId, CancellationToken ct);
    Task DeleteAsync(PersonId id, CancellationToken ct);

}
