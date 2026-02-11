using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Movie;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.Movies.Cast;

public sealed class MovieCastService : IMovieCastService
{
    private readonly IMovieExternalClient _client;
    private readonly ILogger<MovieCastService> _logger;

    public MovieCastService(IMovieExternalClient client, ILogger<MovieCastService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<MovieCastResponse>> GetCastAsync(MovieCastRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<MovieCastService>(nameof(GetCastAsync), "Start MovieId={MovieId}", request.MovieId);

        var idResult = MovieId.Create(request.MovieId);
        if (idResult.IsFailure)
        {
            _logger.Debug<MovieCastService>(nameof(GetCastAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<MovieCastResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetMovieCastAsync(idResult.Value!, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Debug<MovieCastService>(nameof(GetCastAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<MovieCastResponse>.Fail(result.Error);
        }

        List<CastMemberDto> cast = [.. result.Value!.Select(CastMemberMapper.ToDto)];
        _logger.Info<MovieCastService>(nameof(GetCastAsync), "Done castCount={Count}", cast.Count);
        return Result<MovieCastResponse>.Ok(new MovieCastResponse(cast));
    }
}
