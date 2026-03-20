using MB.Application.Interfaces.Persistence;
using MB.Application.Logging;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Person;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Infrastructure.Database
{
    public class PersonWriteRepository : IPersonWriteRepository
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<MovieWriteRepository> _logger;
        public PersonWriteRepository(ApplicationDbContext dbContext, ILogger<MovieWriteRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }
        public async Task UpsertPersonAsync(Person person, CancellationToken cancellationToken)
        {
            try
            {
                var existing = await _dbContext.People
                    .FirstOrDefaultAsync(p => p.Id == person.Id, cancellationToken);

                if (existing is not null)
                {
                    existing.UpdateFrom(person);
                    return;
                }
                _dbContext.People.Add(person);
            }
            catch (Exception ex)
            {
                _logger.Error<PersonWriteRepository>(ex, nameof(UpsertPersonAsync), "Upsert failed {PersonId}", person.Id);
                throw;
            }
        }
        public async Task InsertPersonPlaceholderAsync(PersonId personId, CancellationToken cancellationToken)
        {
            try
            {

                var tracked = _dbContext.ChangeTracker
                    .Entries<Person>()
                    .Any(e => e.Entity.Id == personId);

                if (tracked)
                    return;

                var exists = await _dbContext.People
                    .AnyAsync(p => p.Id == personId, cancellationToken);

                if (exists)
                    return;

                var result = Person.Create(
                    personId,
                    PersonName.Create("Unknown").Value!,
                    Gender.Unknown,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null
                );

                if (result.IsSuccess)
                {
                    _dbContext.People.Add(result.Value!);
                }
            }
            catch (Exception ex)
            {
                _logger.Error<PersonWriteRepository>(ex, nameof(InsertPersonPlaceholderAsync), "Insert person failed {PersonId}", personId.Value);
                throw;
            }
        }
        public async Task DeleteAsync(PersonId id, CancellationToken ct)
        {
            try
            {

                var person = await _dbContext.People
                    .FirstOrDefaultAsync(x => x.Id == id, ct);

                if (person == null)
                    return;

                _dbContext.People.Remove(person);
            }
            catch (Exception ex)
            {
                _logger.Error<PersonWriteRepository>(ex, nameof(DeleteAsync), "Delete failed {PersonId}", id);
                throw;
            }
        }
    }
}
