using MB.Domain.Entities;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Interfaces.Persistence;

public interface IPersonReadRepository
{
    Task<bool> HasDetailsAsync(PersonId personId, CancellationToken ct);
    Task<Person?> GetByIdAsync(PersonId id, CancellationToken ct);
    Task<bool> ExistsAsync(PersonId id, CancellationToken ct);
}
