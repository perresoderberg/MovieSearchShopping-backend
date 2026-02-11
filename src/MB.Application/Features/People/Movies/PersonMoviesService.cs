using MB.Application.Features.Movies.Common;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Services;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.ValueObjects.Person;
using Microsoft.Extensions.Logging;

namespace MB.Application.Features.People.Movies;

public sealed class PersonMoviesService : IPersonMoviesService
{
    private readonly IMovieExternalClient _client;
    private readonly ILogger<PersonMoviesService> _logger;

    public PersonMoviesService(IMovieExternalClient client, ILogger<PersonMoviesService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<Result<PersonMoviesResponse>> GetMoviesAsync(PersonMoviesRequest request, CancellationToken cancellationToken)
    {
        _logger.Info<PersonMoviesService>(nameof(GetMoviesAsync), "Start PersonId={PersonId}", request.PersonId);

        var idResult = PersonId.Create(request.PersonId);
        if (idResult.IsFailure)
        {
            _logger.Debug<PersonMoviesService>(nameof(GetMoviesAsync), "Return failure code={Code} message={Message}", idResult.Error.Code, idResult.Error.Message);
            return Result<PersonMoviesResponse>.Fail(idResult.Error);
        }

        var result = await _client.GetPersonMoviesAsync(idResult.Value!, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Debug<PersonMoviesService>(nameof(GetMoviesAsync), "Return failure code={Code} message={Message}", result.Error.Code, result.Error.Message);
            return Result<PersonMoviesResponse>.Fail(result.Error);
        }

        List<MovieDetailsDto> movies = [.. result.Value!.Select(m => MovieDetailsMapper.ToDto(m))];
        _logger.Info<PersonMoviesService>(nameof(GetMoviesAsync), "Done moviesCount={Count}", movies.Count);
        return Result<PersonMoviesResponse>.Ok(new PersonMoviesResponse(movies));
    }
}
