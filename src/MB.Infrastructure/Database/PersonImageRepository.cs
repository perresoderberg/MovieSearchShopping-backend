using MB.Application.Interfaces.Persistence;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Person;
using Microsoft.EntityFrameworkCore;

namespace MB.Infrastructure.Database;

public class PersonImageRepository : IPersonImageRepository
{
    private readonly ApplicationDbContext _dbContext;

    public PersonImageRepository(ApplicationDbContext context)
    {
        _dbContext = context;
    }

    public async Task<bool> ExistsForPerson(PersonId personId, CancellationToken ct)
    {
        return await _dbContext.PersonImages
            .AnyAsync(x => x.PersonId == personId, ct);
    }

    public async Task UpsertImageAsync(PersonImage entity, CancellationToken ct)
    {
        var exists = await _dbContext.PersonImages
            .AnyAsync(x =>
                x.PersonId == entity.PersonId &&
                x.Path == entity.Path,
                ct);

        if (!exists)
            _dbContext.PersonImages.Add(entity);
    }
    public async Task<List<PersonImage>> GetImagesForPersonAsync(PersonId personId, CancellationToken ct)
    {
        return await _dbContext.PersonImages
            .Where(x => x.PersonId == personId)
            .ToListAsync(ct);
    }
}
