using MB.Application.Features.Movies.Requests;
using MB.Application.Features.People.Mappers;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Application.Utilities;
using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.Models;
using MB.Domain.ValueObjects.Movie;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies;

public class MovieCommandService : IMovieCommandService
{
    private readonly IMovieReadRepository _movieReadRepository;
    private readonly IMovieWriteRepository _movieWriteRepository;
    private readonly IPersonWriteRepository _personWriteRepository;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<MovieCommandService> _logger;
    private readonly IExternalClient _client;

    public MovieCommandService(IMovieReadRepository movieReadRepository, IApplicationDbContext context, ILogger<MovieCommandService> logger,
                                 IExternalClient client, IPersonWriteRepository personWriteRepository, IMovieWriteRepository movieWriteRepository)
    {
        _movieReadRepository = movieReadRepository;
        _context = context;
        _logger = logger;
        _client = client;
        _personWriteRepository = personWriteRepository;
        _movieWriteRepository = movieWriteRepository;
    }

    public async Task<Result> SyncMovieDetailsAsync(MovieId movieId, CancellationToken ct)
    {
        try
        {

            var result = await _client.GetMovieDetailsAsync(movieId, ct);

            if (result.IsFailure)
                return Result.Fail(result.Error);

            var apiMovie = result.Value!;

            var movie = await _movieReadRepository.GetByIdAsync(movieId, ct);

            if (movie == null)
            {
                movie = apiMovie.Movie;
                await _movieWriteRepository.AddAsync(movie, ct);
            }
            else
            {
                movie.UpdateFrom(apiMovie.Movie);
            }

            var genreIds = await _context.Genres
                .Where(g => apiMovie.GenreIds.Contains(g.MovieGenreId))
                .Select(g => g.Id)
                .ToListAsync(ct);

            movie.SetGenres(genreIds);

            await _context.SaveChangesAsync(ct);

            return Result.Ok();

        }
        catch (Exception ex)
        {

            throw;
        }
    }
    public async Task<Result<string>> UpdateAsync(int id, UpdateMovieRequest request, string? etag, CancellationToken ct)
    {
        if (etag == null)
            return Result<string>.Fail(
                ErrorCodes.PreconditionRequired,
                "If-Match header required");

        var movie = await _context.Movies
            .FirstOrDefaultAsync(x => x.Id.Value == id, ct);

        if (movie == null)
            return Result<string>.Fail(ErrorCodes.NotFound, "Movie not found");

        var clientVersion = ETagHelper.FromETag(etag);

        _context.Entry(movie)
            .Property(x => x.RowVersion)
            .OriginalValue = clientVersion;

        var updateResult = movie.UpdateEditableFields(
            request.Title,
            request.Overview,
            request.ReleaseDate,
            request.Runtime,
            request.Tagline,
            request.VoteAverage,
            request.VoteCount,
            request.Popularity,
            request.Budget,
            request.Revenue);

        if (updateResult.IsFailure)
            return Result<string>.Fail(updateResult.Error);

        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<string>.Fail(ErrorCodes.ConcurrencyConflict, "Movie updated by another user");
        }

        return Result<string>.Ok(ETagHelper.ToETag(movie.RowVersion));
    }

    public async Task SyncCreditsAsync(MovieId movieId, IEnumerable<MovieCreditModel> credits, CancellationToken ct)
    {
        try
        {
            var movieExists = await _movieReadRepository.ExistsAsync(movieId, ct);

            if (!movieExists)
            {
                _logger.Warning<MovieCommandService>("Skipping credits because movie {MovieId} does not exist", movieId.Value.ToString());
                return;
            }

            var selectedCredits = credits
                .Where(x =>
                    x.Department == DepartmentType.Directing ||
                    x.Department == DepartmentType.Production)
                .Concat(
                    credits
                        .Where(x => x.Department == DepartmentType.Acting)
                        .Take(Constants.NUMBER_OF_ACTORS_PER_MOVIE))
                .ToList();

            foreach (var member in selectedCredits)
            {
                var person = PersonMapper.ToEntity(member);

                await _personWriteRepository.InsertPersonPlaceholderAsync(
                    person.Id,
                    ct);

                await _movieWriteRepository.UpsertMoviePersonAsync(
                    movieId,
                    member.PersonId,
                    member.Character,
                    member.CreditId,
                    member.Department,
                    ct);
            }
            await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.Error<MovieCommandService>(ex, nameof(SyncCreditsAsync), "Persist credits failed for movie {MovieId}", movieId.Value);
            throw;
        }
    }
    public async Task<Result> DeleteAsync(int movieId, CancellationToken ct)
    {
        var idResult = MovieId.Create(movieId);

        if (idResult.IsFailure)
            return Result.Fail(idResult.Error);

        await _movieWriteRepository.DeleteAsync(idResult.Value!, ct);

        await _context.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
