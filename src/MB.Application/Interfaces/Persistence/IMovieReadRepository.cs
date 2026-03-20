using MB.Application.Features.Movies.DTO;
using MB.Domain.Entities;
using MB.Domain.ValueObjects.Movie;

namespace MB.Application.Interfaces.Persistence;

public interface IMovieReadRepository
{
    Task<MovieDetailsDto?> GetDetailsAsync(MovieId id, CancellationToken ct);
    Task<bool> ExistsAsync(MovieId movieId, CancellationToken ct);
    Task<bool> HasCastAsync(MovieId movieId, CancellationToken ct);
    Task<IReadOnlyList<MovieGenreDto>?> GetMovieGenreListAsync(Movie movie, CancellationToken ct);
    Task<Movie?> GetByIdAsync(MovieId id, CancellationToken ct);
    Task<bool> PingDatabase(CancellationToken ct);
}
