using MB.Application.External;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;

namespace MB.Application.Interfaces.Persistence;
public interface IMovieWriteRepository
{
    Task AddAsync(Movie movie, CancellationToken ct);
    Task UpsertMovieAsync(Movie movie, CancellationToken ct);
    Task UpsertMoviePersonAsync(
            MovieId movieId,
            PersonId personId,
            CharacterName? character,
            CreditId creditId,
            DepartmentType? departmentType,
            CancellationToken ct);
    Task UpsertMovieGenreAsync(GetMovieDetailsResult movieDetails, CancellationToken ct);
    Task DeleteAsync(MovieId id, CancellationToken ct);
    Task UpdateAsync(Movie movie, byte[] originalRowVersion, CancellationToken ct);
}

