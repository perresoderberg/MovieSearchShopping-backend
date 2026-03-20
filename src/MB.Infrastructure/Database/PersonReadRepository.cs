using MB.Application.Interfaces.Persistence;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Person;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Infrastructure.Database;
public class PersonReadRepository : IPersonReadRepository
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<PersonReadRepository> _logger;
    public PersonReadRepository(ApplicationDbContext dbContext, ILogger<PersonReadRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    public async Task<bool> HasDetailsAsync(PersonId personId, CancellationToken ct)
    {
        return await _dbContext.People
            .AnyAsync(p =>
                p.Id == personId &&
                p.Biography != null &&
                p.ImdbId != null,
                ct);
    }
    public async Task<Person?> GetByIdAsync(PersonId id, CancellationToken cancellationToken) =>
        await _dbContext.People
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);




    public async Task<bool> ExistsAsync(PersonId id, CancellationToken cancellationToken)
    {
        return await _dbContext.People
            .AnyAsync(p => p.Id == id, cancellationToken);
    }

}