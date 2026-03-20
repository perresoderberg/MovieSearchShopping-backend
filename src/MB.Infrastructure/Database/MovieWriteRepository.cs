using MB.Application.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Logging;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace MB.Infrastructure.Database;
public class MovieWriteRepository : IMovieWriteRepository
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<MovieWriteRepository> _logger;
    public MovieWriteRepository(ApplicationDbContext dbContext, ILogger<MovieWriteRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    public async Task UpsertMovieAsync(Movie movie, CancellationToken ct)
    {
        try
        {
            var existingMovie = await _dbContext.Movies
                .FirstOrDefaultAsync(x => x.Id == movie.Id, ct);

            if (existingMovie == null)
            {
                _dbContext.Movies.Add(movie);
                return;
            }

            existingMovie.UpdateFrom(movie);
        }
        catch (Exception ex)
        {
            _logger.Error<MovieWriteRepository>(ex, nameof(UpsertMovieAsync), "Movie Upsert failed {MovieId}", movie.Id);
            throw;
        }
    }
 
    public async Task UpsertMoviePersonAsync(
        MovieId movieId,
        PersonId personId,
        CharacterName? character,
        CreditId creditId,
        DepartmentType? departmentType,
        CancellationToken ct)
    {
        try
        {
            var exists = await _dbContext.MoviePeople
                .AnyAsync(x =>
                    x.MovieId == movieId &&
                    x.PersonId == personId &&
                    x.CreditId == creditId &&
                    x.Department == departmentType,
                    ct);

            if (exists)
                return;

            var result = MoviePerson.Create(movieId, personId, character, creditId, departmentType);

            if (result.IsSuccess)
            {
                _dbContext.MoviePeople.Add(result.Value!);
            }
        }
        catch (Exception ex)
        {
            _logger.Error<MovieWriteRepository>(ex, nameof(UpsertMoviePersonAsync), "MoviePerson Upsert failed {MovieId} {PersonId}", movieId.Value, personId.Value);
            throw;
        }
    }

    public async Task UpsertMovieGenreAsync(GetMovieDetailsResult movieDetails, CancellationToken ct)
    {
        try
        {
            var existingGenreIds = await _dbContext.MovieGenres
                .Where(mg => mg.MovieId == movieDetails.Movie.Id)
                .Select(mg => mg.GenreId)
                .ToListAsync(ct);

            var genresByMovieGenreId = await _dbContext.Genres
                .Where(g => movieDetails.GenreIds.Contains(g.MovieGenreId))
                .ToDictionaryAsync(g => g.MovieGenreId, ct);

            foreach (var tmdbGenreId in movieDetails.GenreIds)
            {
                if (!genresByMovieGenreId.TryGetValue(tmdbGenreId, out var genre))
                    continue;

                if (existingGenreIds.Contains(genre.Id))
                    continue;

                var linkResult = MovieGenres.Create(movieDetails.Movie.Id, genre.Id);

                if (linkResult.IsSuccess)
                    _dbContext.MovieGenres.Add(linkResult.Value!);
            }
        }
        catch (Exception ex)
        {
            _logger.Error<MovieWriteRepository>(ex, nameof(UpsertMovieGenreAsync), "MovieGenre Upsert failed {MovieId} {PersonId}", movieDetails.Movie.Id.Value, string.Join(",", movieDetails.GenreIds));
            throw;
        }
    }
    public async Task AddAsync(Movie movie, CancellationToken ct)
    {
        await _dbContext.Movies.AddAsync(movie, ct);
    }
    public async Task DeleteAsync(MovieId id, CancellationToken ct)
    {
        try
        {

            var movie = await _dbContext.Movies
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (movie == null)
                return;

            _dbContext.Movies.Remove(movie);
        }
        catch (Exception ex)
        {
            _logger.Error<MovieWriteRepository>(ex, nameof(DeleteAsync), "Movie Delete failed {MovieId}", id.Value);
            throw;
        }
    }
    public async Task UpdateAsync(Movie movie, byte[] originalRowVersion, CancellationToken ct)
    {
        _dbContext.Entry(movie)
            .Property(x => x.RowVersion)
            .OriginalValue = originalRowVersion;
    }

}
