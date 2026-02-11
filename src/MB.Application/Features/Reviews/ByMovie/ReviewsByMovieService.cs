using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Reviews.ByMovie;

public sealed class ReviewsByMovieService : IReviewsByMovieService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<ReviewsByMovieService> _logger;

    public ReviewsByMovieService(IApplicationDbContext context, ILogger<ReviewsByMovieService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<GetReviewsByMovieResponse>> GetByMovieAsync(GetReviewsByMovieRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<ReviewsByMovieService>(nameof(GetByMovieAsync), "Start MovieId={MovieId} PageNumber={PageNumber}", request.MovieId, request.PageNumber);

        var movieIdResult = MovieId.Create(request.MovieId);
        if (movieIdResult.IsFailure)
            return Result<GetReviewsByMovieResponse>.Fail(movieIdResult.Error);

        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query = _context.MovieReviews
            .AsNoTracking()
            .Where(r => r.MovieId == movieIdResult.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLowerInvariant();
            query = query.Where(r => r.Author.Value.ToLower().Contains(search) || r.Content.Value.ToLower().Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var sortBy = (request.SortBy ?? "Rating").Trim();
        var isDesc = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        var ordered = sortBy.ToLowerInvariant() switch
        {
            "id" => isDesc ? query.OrderByDescending(r => r.Id.Value) : query.OrderBy(r => r.Id.Value),
            "author" => isDesc ? query.OrderByDescending(r => r.Author.Value) : query.OrderBy(r => r.Author.Value),
            "rating" => isDesc ? query.OrderByDescending(r => r.Rating != null ? r.Rating.Value : (decimal?)null) : query.OrderBy(r => r.Rating != null ? r.Rating.Value : (decimal?)null),
            _ => isDesc ? query.OrderByDescending(r => r.Rating != null ? r.Rating.Value : (decimal?)null) : query.OrderBy(r => r.Rating != null ? r.Rating.Value : (decimal?)null)
        };

        var items = await ordered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReviewListItemDto(
                r.Id.Value,
                r.MovieId.Value,
                r.Author.Value,
                r.Rating != null ? r.Rating.Value : null,
                r.Content.Value))
            .ToListAsync(cancellationToken);

        var response = new GetReviewsByMovieResponse(totalCount, items);
        _logger.Info<ReviewsByMovieService>(nameof(GetByMovieAsync), "Done TotalCount={TotalCount} Returned={Count}", totalCount, items.Count);
        return Result<GetReviewsByMovieResponse>.Ok(response);
    }
}
