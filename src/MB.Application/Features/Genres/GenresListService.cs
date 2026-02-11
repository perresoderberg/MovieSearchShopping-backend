using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MB.Application.Features.Genres;

public sealed class GenresListService : IGenresListService
{
    private readonly IApplicationDbContext _context;

    public GenresListService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetAllGenresResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var genres = await _context.Genres
            .AsNoTracking()
            .OrderBy(g => g.MovieGenreId)
            .Select(g => new GenreDto(g.Id, g.MovieGenreId, g.Name))
            .ToListAsync(cancellationToken);

        return Result<GetAllGenresResponse>.Ok(new GetAllGenresResponse(genres));
    }
}
