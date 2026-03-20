using MB.Application.Features.Movies.Requests;
using MB.Application.Features.People.Requests;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Domain.Common;
using MB.Domain.Enums;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
public class MovieDiscoveryBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MovieDiscoveryBackgroundService> _logger;
    private List<string> _words = [];
    private readonly Random _random = new();
    private readonly IHostApplicationLifetime _lifetime;

    private const long SLEEP_SEC = 5*60;

    public MovieDiscoveryBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<MovieDiscoveryBackgroundService> logger,
        IHostEnvironment env,
        IHostApplicationLifetime lifetime)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _lifetime = lifetime;

        var path = Path.Combine(env.ContentRootPath, "Resources", "english-words.txt");

        if (!File.Exists(path))
        {
            _logger.LogWarning("Word list file not found at {Path}. Movie discovery will not run.", path);

            _words = new List<string>();
            return;
        }


        _words = File.ReadLines(path)
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        Shuffle(_words);

        _logger.LogInformation("Loaded {Count} words from {Path} for movie discovery.", _words.Count, path);
    }
    private void Shuffle(List<string> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Movie discovery service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunDiscovery(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Movie discovery failed");
                throw;
            }

            await Task.Delay(TimeSpan.FromSeconds(SLEEP_SEC), stoppingToken);
        }
    }

    private async Task RunDiscovery(CancellationToken ct)
    {
        try
        {

            if (_words.Count == 0)
                return;

            var word = _words[_random.Next(_words.Count)];

            _logger.LogInformation("Searching movies with keyword {Word}", word);

            using var scope = _scopeFactory.CreateScope();

            var movieApplicationService = scope.ServiceProvider
                .GetRequiredService<IMovieApplicationService>();

            var movieQueryService = scope.ServiceProvider
                .GetRequiredService<IMovieQueryService>();

            var movieCommandService = scope.ServiceProvider
                .GetRequiredService<IMovieCommandService>();

            var personApplicationService = scope.ServiceProvider
                .GetRequiredService<IPersonApplicationService>();

            var personQueryService = scope.ServiceProvider
                .GetRequiredService<IPersonQueryService>();

            var movieReadRepository = scope.ServiceProvider
                .GetRequiredService<IMovieReadRepository>();

            var movieWriteRepository = scope.ServiceProvider
                .GetRequiredService<IMovieWriteRepository>();

            var personRepository = scope.ServiceProvider
                .GetRequiredService<IPersonReadRepository>();

            var personImageRepository = scope.ServiceProvider
                .GetRequiredService<IPersonImageRepository>();

            var movieReviewRepository = scope.ServiceProvider
                .GetRequiredService<IMovieReviewRepository>();

            var searchResult = await movieQueryService.SearchAsync(new SearchMoviesRequest(Title: word), ct);

            if (searchResult.IsFailure)
            {
                _logger.LogWarning("SearchMovies failed: {Code} {Message}", searchResult.Error.Code, searchResult.Error.Message);

                return;
            }

            var movies = searchResult.Value!.Movies;

            if (movies.Count == 0)
            {
                _logger.LogInformation("No movies found for keyword {Word}", word);
                return;
            }

            foreach (var movie in movies.Take(Constants.NUMBER_OF_MOVIES_PER_SEARCH))
            {
                _logger.LogInformation("Processing movie {MovieId} {Title}", movie.Id, movie.Title);

                var movieId = MovieId.Create(movie.Id);

                if (!await movieReadRepository.ExistsAsync(movieId.Value, ct))
                {
                    var request = new MovieDetailsRequest(movieId.Value.Value);
                    await movieApplicationService.HandleGetMovieDetailsAsync(request, ct);
                }

                if (!await movieReadRepository.HasCastAsync(movieId.Value, ct))
                {
                    var credits = await movieQueryService.GetCreditAsync(new MovieCastRequest(movie.Id), ct);

                    if (credits.IsFailure)
                    {
                        _logger.LogWarning("GetCastAsync failed for movie {MovieId}: {Message}", movie.Id, credits.Error.Message);

                        continue;
                    }

                    var selectedCredit = credits.Value!.Cast
                        .Where(x =>
                            x.Department == DepartmentType.Directing ||
                            x.Department == DepartmentType.Production)
                        .Concat(
                            credits.Value!.Cast
                                .Where(x => x.Department == DepartmentType.Acting)
                                .Take(Constants.NUMBER_OF_ACTORS_PER_MOVIE))
                        .ToList();

                    foreach (var member in selectedCredit)
                    {
                        var personId = PersonId.Create(member.Id).Value;

                        if (!await personRepository.HasDetailsAsync(personId, ct))
                        {
                            var query = new PersonDetailsRequest(personId.Value);
                            await personApplicationService.GetDetailsAsync(query, ct);
                        }

                        if (!await personImageRepository.ExistsForPerson(personId, ct))
                        {
                            var query = new PersonImagesRequest(personId.Value);
                            await personApplicationService.GetImagesAsync(query, ct);
                        }
                    }
                }

                if (!await movieReviewRepository.ExistsForMovie(movieId.Value, ct))
                {
                    await movieQueryService.GetReviewsAsync(new MovieReviewsRequest(movie.Id), ct);
                }
            }
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}