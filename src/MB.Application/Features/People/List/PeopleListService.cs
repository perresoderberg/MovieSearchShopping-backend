using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People.List;

public sealed class PeopleListService : IPeopleListService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<PeopleListService> _logger;

    public PeopleListService(IApplicationDbContext context, ILogger<PeopleListService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetAllPeopleResponse>> GetAllAsync(GetAllPeopleRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<PeopleListService>(nameof(GetAllAsync), "Start PageNumber={PageNumber} PageSize={PageSize}", request.PageNumber, request.PageSize);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.People.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(p => p.Name.Value.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var sortBy = (request.SortBy ?? "Name").Trim();
        var isDesc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy.ToLowerInvariant() switch
        {
            "popularity" => isDesc ? query.OrderByDescending(p => p.Popularity != null ? p.Popularity.Value : (double?)null) : query.OrderBy(p => p.Popularity != null ? p.Popularity.Value : (double?)null),
            "id" => isDesc ? query.OrderByDescending(p => p.Id.Value) : query.OrderBy(p => p.Id.Value),
            "gender" => isDesc ? query.OrderByDescending(p => p.Gender) : query.OrderBy(p => p.Gender),
            _ => isDesc ? query.OrderByDescending(p => p.Name.Value) : query.OrderBy(p => p.Name.Value)
        };

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PersonListItemDto(
                p.Id.Value,
                p.Name.Value,
                (int)p.Gender,
                p.Popularity != null ? p.Popularity.Value : null,
                p.ProfilePath != null ? p.ProfilePath.Value : null))
            .ToListAsync(cancellationToken);

        var response = new GetAllPeopleResponse(items, totalCount);
        _logger.Info<PeopleListService>(nameof(GetAllAsync), "Done TotalCount={TotalCount} Returned={Count}", totalCount, items.Count);
        return Result<GetAllPeopleResponse>.Ok(response);
    }
}
