using MB.Application.Features.Movies.Common;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies.List;

public sealed class MoviesListService : IMoviesListService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<MoviesListService> _logger;

    public MoviesListService(IApplicationDbContext context, ILogger<MoviesListService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetAllMoviesResponse>> GetAllAsync(GetAllMoviesRequest request, CancellationToken cancellationToken)
    {

        _logger.Info<MoviesListService>(nameof(GetAllAsync), "Start PageNumber={PageNumber} PageSize={PageSize}", request.PageNumber, request.PageSize);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.Movies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(m => m.Title.Value.ToLower().Contains(search));
        }

        var sortBy = (request.SortBy ?? "Title").Trim();
        var isDesc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy.ToLowerInvariant() switch
        {
            "id" => isDesc ? query.OrderByDescending(m => m.Id.Value) : query.OrderBy(m => m.Id.Value),
            "releasedate" or "release_date" => isDesc ? query.OrderByDescending(m => m.ReleaseDate != null ? m.ReleaseDate.Value : default) : query.OrderBy(m => m.ReleaseDate != null ? m.ReleaseDate.Value : default),
            "popularity" => isDesc ? query.OrderByDescending(m => m.Popularity != null ? m.Popularity.Value : (double?)null) : query.OrderBy(m => m.Popularity != null ? m.Popularity.Value : (double?)null),
            "voteaverage" or "vote_average" => isDesc ? query.OrderByDescending(m => m.VoteAverage != null ? m.VoteAverage.Value : (decimal?)null) : query.OrderBy(m => m.VoteAverage != null ? m.VoteAverage.Value : (decimal?)null),
            _ => isDesc ? query.OrderByDescending(m => m.Title.Value) : query.OrderBy(m => m.Title.Value)
        };

        var movies = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = movies.Select(m => MovieDetailsMapper.ToDto(m)).ToList();
        var response = new GetAllMoviesResponse(dtos);
        _logger.Info<MoviesListService>(nameof(GetAllAsync), "Done Returned={Count}", dtos.Count);
        return Result<GetAllMoviesResponse>.Ok(response);
    }
}
