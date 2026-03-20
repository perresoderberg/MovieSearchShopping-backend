using MB.Application.Features.Movies.DTO;
using MB.Application.Interfaces.Persistence;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;

namespace MB.Infrastructure.Database;

public sealed class MovieReadRepository : IMovieReadRepository
{
    private readonly IApplicationDbContext _dbContext;

    public MovieReadRepository(IApplicationDbContext context)
    {
        _dbContext = context;
    }

    public async Task<MovieDetailsDto?> GetDetailsAsync(MovieId id, CancellationToken ct)
    {
        return await _dbContext.Movies
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailsDto(
                m.Id.Value,
                m.Title.Value,
                m.Overview != null ? m.Overview.Value : null,
                m.Homepage != null ? m.Homepage.Value.ToString() : null,
                m.ReleaseDate != null ? m.ReleaseDate.Value.ToString() : null,
                m.Runtime != null ? m.Runtime.Value : null,
                m.Tagline != null ? m.Tagline.Value : null,
                m.VoteAverage != null ? m.VoteAverage.Value : null,
                m.VoteCount != null ? m.VoteCount.Value : null,
                m.Popularity != null ? m.Popularity.Value : null,
                m.OriginalLanguage.Value,
                m.Budget != null ? m.Budget.Value : null,
                m.PosterPath != null ? m.PosterPath.Value : null,
                m.Revenue != null ? m.Revenue.Value : null,
                m.ImdbId != null ? m.ImdbId.Value : null,
                m.OriginalCountry != null ? m.OriginalCountry.Value : null,
                m.MovieGenres
                    .Select(g => new MovieGenreDto(
                        g.Genre.Id,
                        g.Genre.Name))
                    .ToList(),
                m.RowVersion,
                m.LastModifiedUtc
            ))
            .FirstOrDefaultAsync(ct);
    }
    public async Task<bool> ExistsAsync(MovieId movieId, CancellationToken ct)
    {
        return await _dbContext.Movies
            .AnyAsync(x => x.Id == movieId, ct);
    }

    public async Task<bool> HasCastAsync(MovieId movieId, CancellationToken ct)
    {
        return await _dbContext.MoviePeople
            .AnyAsync(x => x.MovieId == movieId, ct);
    }
    public async Task<IReadOnlyList<MovieGenreDto>?> GetMovieGenreListAsync(Movie movie, CancellationToken ct)
    {
        return await _dbContext.MovieGenres
            .Where(mg => mg.MovieId == movie.Id)
            .Select(g => new MovieGenreDto(g.Genre.Id, g.Genre.Name))
            .ToListAsync(ct);
    }

    public async Task<Movie?> GetByIdAsync(MovieId id, CancellationToken ct) =>

        await _dbContext.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct);
    public async Task<List<MoviePerson>> GetMovieCastAsync(MovieId movieId, CancellationToken ct)
    {
        return await _dbContext.MoviePeople
            .Include(mp => mp.Person)
            .Where(mp => mp.MovieId == movieId)
            .ToListAsync(ct);
    }
    public async Task<bool> PingDatabase(CancellationToken ct) => await _dbContext.Database.CanConnectAsync(ct);
}