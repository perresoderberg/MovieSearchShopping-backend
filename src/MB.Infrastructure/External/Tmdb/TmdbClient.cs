using MB.Application.External;
using MB.Application.Features.People.Mappers;
using MB.Application.Interfaces.External;
using MB.Application.Logging;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.Enums;
using MB.Domain.Models;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.MoviePerson;
using MB.Domain.ValueObjects.Person;
using MB.Domain.ValueObjects.PersonImage;
using MB.Domain.ValueObjects.Review;
using MB.Extensions;
using MB.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MB.Infrastructure.External.Tmdb;
internal record PageProcessingResult(TmdbSearchMovie? ExactMatch, Error? Error);
public sealed class TmdbClient : IExternalClient
{
    private const string EnglishLanguageCode = "en";


    private readonly HttpClient _httpClient;
    private readonly TmdbOptions _options;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ILogger<TmdbClient> _logger;

    public TmdbClient(HttpClient httpClient, IOptions<TmdbOptions> options, ILogger<TmdbClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<Movie>>> FindMoviesByNameAsync(
        SearchByNameQuery query,
        CancellationToken cancellationToken)
    {
        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "Start {@Query}", query);

        var title = query.Title.Value;
        var maxPages = _options.MaxSearchPages;
        var maxSearchResults = _options.MaxSearchResults;
        var filteredMovies = new ConcurrentBag<TmdbSearchMovie>();
        var semaphore = new SemaphoreSlim(_options.MaxConcurrentRequests);

        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "About to process {Count} pages in parallel (max {MaxConcurrent} concurrent)", maxPages, _options.MaxConcurrentRequests);

        // TaskCompletionSource to coordinate first exact match
        var exactMatchTcs = new TaskCompletionSource<TmdbSearchMovie>(TaskCreationOptions.RunContinuationsAsynchronously);

        var tasks = Enumerable.Range(1, maxPages)
            .Select(page => ProcessPageAsync(
                page,
                nameof(FindMoviesByNameAsync),
                "/search/movie",
                BuildSearchQuery(title, query.Year, page),
                semaphore,
                cancellationToken,
                filteredMovies,
                exactMatchTcs))
            .ToList();

        // Wait for either exact match or all pages to complete
        var completed = await Task.WhenAny(exactMatchTcs.Task, Task.WhenAll(tasks));

        // If exact match found, return immediately
        if (completed == exactMatchTcs.Task)
        {
            var exactMatch = await exactMatchTcs.Task;
            var movieResult = MapSearchMovie(exactMatch);
            if (movieResult.IsFailure)
            {
                return Result<IReadOnlyList<Movie>>.Fail(movieResult.Error);
            }
            return Result<IReadOnlyList<Movie>>.Ok(new[] { movieResult.Value! });
        }

        // All tasks completed ? check for real errors
        var pageResults = await Task.WhenAll(tasks);
        var errorResult = pageResults.FirstOrDefault(r => r.Error is not null);
        if (errorResult?.Error is { } error)
        {
            _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "Returning first error encountered");
            return Result<IReadOnlyList<Movie>>.Fail(error);
        }

        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "Total filtered movies across all pages: {Count}", filteredMovies.Count);

        if (filteredMovies.IsEmpty)
        {
            _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "No movies found after filtering");
            return Result<IReadOnlyList<Movie>>.Ok(Array.Empty<Movie>());
        }

        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "No exact matches - returning top 10 by popularity");

        var movies = filteredMovies
            .OrderByDescending(m => m.VoteAverage ?? 0)
            .ThenByDescending(m => m.VoteCount ?? 0)
            .DistinctBy(m => m.Title)
            .Take(maxSearchResults)
            .Select(tmdbMovie => (tmdbMovie, result: MapSearchMovie(tmdbMovie)))
            .Where(tuple =>
            {
                if (tuple.result.IsFailure)
                {
                    _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "Failed to map movie {MovieId}: {Error}",
                        tuple.tmdbMovie.Id, tuple.result.Error.Message);
                    return false;
                }
                return true;
            })
            .Select(tuple => tuple.result.Value!)
            .ToList();

        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "All Returned Movies:");
        movies.ForEach(x =>
        {
            _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "  {Movie}", $"Title:{x.Title.Value}\t\t{x.Popularity.Value}\t\tVoteCount:{x.VoteCount.Value}\tVoteAverage:{x.VoteAverage.Value}");
        });

        _logger.Debug<TmdbClient>(nameof(FindMoviesByNameAsync), "Return {Count} movies", movies.Count);
        return Result<IReadOnlyList<Movie>>.Ok(movies);
    }

    private async Task<PageProcessingResult> ProcessPageAsync(
        int pageNum,
        string callerMethodName,
        string endpoint,
        Dictionary<string, string?> queryParams,
        SemaphoreSlim semaphore,
        CancellationToken cancellationToken,
        ConcurrentBag<TmdbSearchMovie> filteredMovies,
        TaskCompletionSource<TmdbSearchMovie>? exactMatchTcs)
    {
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            if (exactMatchTcs != null && exactMatchTcs.Task.IsCompleted)
            {
                _logger.Debug<TmdbClient>(callerMethodName, "Page {Page} - Cancelled", pageNum);
                return new PageProcessingResult(null, null);
            }

            _logger.Debug<TmdbClient>(callerMethodName, "Processing page {Page} ThreadId:{ThreadId}", pageNum, Thread.CurrentThread.ManagedThreadId);
            var response = await GetAsync<TmdbPagedResponse<TmdbSearchMovie>>(
                endpoint,
                queryParams,
                cancellationToken);

            if (response.IsFailure)
            {
                _logger.Debug<TmdbClient>(callerMethodName, "Page {Page} - Return failure code={Code} message={Message}", pageNum, response.Error.Code, response.Error.Message);
                return new PageProcessingResult(null, response.Error);
            }

            var pageFilteredMovies = response.Value!.Results
                .Where(item =>
                    item.Title.HasValue() &&
                    item.OriginalLanguage?.Equals(EnglishLanguageCode, StringComparison.OrdinalIgnoreCase) == true &&
                    item.VoteCount >= _options.MinVoteCount)
                .OrderByDescending(m => m.VoteAverage ?? 0)
                .ThenByDescending(m => m.VoteCount ?? 0);
            if (queryParams.TryGetValue("query", out string title ) 
                    && title.HasValue() 
                    && exactMatchTcs != null)
            {
                var exactMatch = pageFilteredMovies
                .FirstOrDefault(m =>
                    string.Equals(m.Title, title, StringComparison.OrdinalIgnoreCase));

                if (exactMatch != null)
                {
                    exactMatchTcs.TrySetResult(exactMatch);
                    return new PageProcessingResult(exactMatch, null);
                }
            }
            foreach (var movie in pageFilteredMovies.ToList())
            {
                _logger.Debug<TmdbClient>(callerMethodName, "Page {Page} - Add this movie to the list {Movie} - ThreadId:{ThreadId}", pageNum, string.Join(',', movie.Id, movie.Title, movie.Popularity, movie.VoteCount), Thread.CurrentThread.ManagedThreadId);
                filteredMovies.Add(movie);
            }

            return new PageProcessingResult(null, null);
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task<Result<IReadOnlyList<Movie>>> FindMoviesByFiltersAsync(
        SearchByFiltersQuery query,
        CancellationToken cancellationToken)
    {
        _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "Start {@Query}", query);

        var maxPages = _options.MaxSearchPages;
        var maxSearchResults = _options.MaxSearchResults;
        var filteredMovies = new ConcurrentBag<TmdbSearchMovie>();
        var semaphore = new SemaphoreSlim(_options.MaxConcurrentRequests);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "About to process {Count} pages in parallel (max {MaxConcurrent} concurrent)", maxPages, _options.MaxConcurrentRequests);

        var tasks = Enumerable.Range(1, maxPages)
            .Select(page => ProcessPageAsync(
                page,
                nameof(FindMoviesByFiltersAsync),
                "/discover/movie",
                BuildDiscoverQuery(query, page),
                semaphore,
                cancellationToken,
                filteredMovies,
                null))
            .ToList();

        var results = await Task.WhenAll(tasks);

        _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "Total filtered movies across all pages: {Count}", filteredMovies.Count);

        if (filteredMovies.Count == 0)
        {
            _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "No movies found after filtering");
            return Result<IReadOnlyList<Movie>>.Ok(Array.Empty<Movie>());
        }

        var errorResult = results.FirstOrDefault(r => r is not null)?.Error;
        if (errorResult is { } error)
        {
            _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "Returning first error encountered");
            return Result<IReadOnlyList<Movie>>.Fail(error);
        }

        var movies = filteredMovies
            .DistinctBy(m => m.Title)
            .OrderByDescending(m => m.VoteAverage ?? 0)
            .ThenByDescending(m => m.VoteCount ?? 0)
            .Take(maxSearchResults)
            .Select(tmdbMovie => (tmdbMovie, result: MapSearchMovie(tmdbMovie)))
            .Where(tuple =>
            {
                if (tuple.result.IsFailure)
                {
                    _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "Failed to map movie {MovieId}: {Error}", 
                        tuple.tmdbMovie.Id, tuple.result.Error.Message);
                    return false;
                }
                return true;
            })
            .Select(tuple => tuple.result.Value!)
            .ToList();

        _logger.Debug<TmdbClient>(nameof(FindMoviesByFiltersAsync), "Return {Count} movies", movies.Count);
        return Result<IReadOnlyList<Movie>>.Ok(movies);
    }

    public async Task<Result<GetMovieDetailsResult>> GetMovieDetailsAsync(MovieId movieId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbMovieDetails>(
            $"/movie/{movieId.Value}",
            new Dictionary<string, string?>
            {
                ["language"] = _options.Language
            },
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<GetMovieDetailsResult>.Fail(response.Error);
        }

        var mapped = MapMovie(response.Value!);
        if (mapped.IsFailure)
            return Result<GetMovieDetailsResult>.Fail(mapped.Error);

        var genreIds = response.Value!.Genres.Select(g => g.Id).ToList();
        return Result<GetMovieDetailsResult>.Ok(new GetMovieDetailsResult(mapped.Value!, genreIds));
    }

    public async Task<Result<IReadOnlyList<MovieCreditModel>>> GetMovieCreditAsync(
    MovieId movieId,
    CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbCreditsResponse>(
            $"/movie/{movieId.Value}/credits",
            new Dictionary<string, string?>
            {
                ["language"] = _options.Language
            },
            cancellationToken);

        if (response.IsFailure)
            return Result<IReadOnlyList<MovieCreditModel>>.Fail(response.Error);

        var result = new List<MovieCreditModel>();

        foreach (var cast in response.Value!.Cast)
        {
            var mapped = MapCastMember(cast);
            if (mapped.IsFailure)
                return Result<IReadOnlyList<MovieCreditModel>>.Fail(mapped.Error);

            result.Add(mapped.Value!);
        }

        foreach (var crew in response.Value!.Crew)
        {
            var mapped = MapCrewMember(crew);
            if (mapped.IsFailure)
                return Result<IReadOnlyList<MovieCreditModel>>.Fail(mapped.Error);

            result.Add(mapped.Value!);
        }

        return Result<IReadOnlyList<MovieCreditModel>>.Ok(result);
    }

    public async Task<Result<IReadOnlyList<Movie>>> GetPersonMoviesAsync(
        PersonId personId,
        CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbPersonMovieCredits>(
            $"/person/{personId.Value}/movie_credits",
            new Dictionary<string, string?>
            {
                ["language"] = _options.Language
            },
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<IReadOnlyList<Movie>>.Fail(response.Error);
        }

        var movies = new List<Movie>();
        foreach (var item in response.Value!.Cast)
        {
            var mapped = MapMovie(item);
            if (mapped.IsFailure)
            {
                return Result<IReadOnlyList<Movie>>.Fail(mapped.Error);
            }

            movies.Add(mapped.Value!);
        }

        return Result<IReadOnlyList<Movie>>.Ok(movies);
    }

    public async Task<Result<Person>> GetPersonDetailsAsync(PersonId personId, CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbPersonDetails>(
            $"/person/{personId.Value}",
            new Dictionary<string, string?>
            {
                ["language"] = _options.Language
            },
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<Person>.Fail(response.Error);
        }

        var mapped = MapPerson(response.Value!);
        if (mapped.IsFailure)
            return Result<Person>.Fail(response.Error);

        return Result<Person>.Ok(mapped.Value!);
    }

    public async Task<Result<IReadOnlyList<PersonImageModel>>> GetPersonImagesAsync(
        PersonId personId,
        CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbPersonImages>(
            $"/person/{personId.Value}/images",
            null,
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<IReadOnlyList<PersonImageModel>>.Fail(response.Error);
        }

        var images = new List<PersonImageModel>();
        foreach (var profile in response.Value!.Profiles)
        {
            var mapped = MapPersonImage(profile);
            if (mapped.IsFailure)
            {
                return Result<IReadOnlyList<PersonImageModel>>.Fail(mapped.Error);
            }

            images.Add(mapped.Value!);
        }

        return Result<IReadOnlyList<PersonImageModel>>.Ok(images);
    }

    public async Task<Result<IReadOnlyList<MovieReview>>> GetMovieReviewsAsync(
        MovieId movieId,
        CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbMovieReviews>(
            $"/movie/{movieId.Value}/reviews",
            new Dictionary<string, string?>
            {
                ["language"] = _options.Language,
                ["page"] = "1"
            },
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<IReadOnlyList<MovieReview>>.Fail(response.Error);
        }

        var reviews = new List<MovieReview>();
        foreach (var review in response.Value!.Results)
        {
            var mapped = MapMovieReview(movieId, review);
            if (mapped.IsFailure)
            {
                return Result<IReadOnlyList<MovieReview>>.Fail(mapped.Error);
            }

            reviews.Add(mapped.Value!);
        }

        return Result<IReadOnlyList<MovieReview>>.Ok(reviews);
    }

    public async Task<Result<ReviewDetailsModel>> GetReviewDetailsAsync(
        ReviewId reviewId,
        CancellationToken cancellationToken)
    {
        var response = await GetAsync<TmdbReviewDetails>(
            $"/review/{reviewId.Value}",
            null,
            cancellationToken);

        if (response.IsFailure)
        {
            return Result<ReviewDetailsModel>.Fail(response.Error);
        }

        return MapReviewDetails(response.Value!);
    }

    private Dictionary<string, string?> BuildSearchQuery(string title, int? year, int page)
    {
        _logger.Debug<TmdbClient>(nameof(BuildSearchQuery), "Enter title={Title} year={Year} page={Page}", title, year, page);
        var query = new Dictionary<string, string?>
        {
            ["query"] = title,
            ["include_adult"] = _options.IncludeAdult.ToString().ToLowerInvariant(),
            ["language"] = _options.Language,
            ["region"] = _options.Region,
            ["page"] = page.ToString()
        };

        if (year.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildSearchQuery), "Add year to query - year={Year}", year.Value);
            query["year"] = year.Value.ToString();
        }

        _logger.Debug<TmdbClient>(nameof(BuildSearchQuery), "Return {@Query}", query);
        return query;
    }

    private Dictionary<string, string?> BuildDiscoverQuery(SearchByFiltersQuery request, int page)
    {
        _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "Enter {@Request} page={Page}", request, page);
        var query = new Dictionary<string, string?>
        {
            ["include_adult"] = _options.IncludeAdult.ToString().ToLowerInvariant(),
            ["include_video"] = _options.IncludeVideo.ToString().ToLowerInvariant(),
            ["language"] = _options.Language,
            ["region"] = _options.Region,
            ["sort_by"] = _options.SortBy,
            ["with_origin_country"] = _options.WithOriginCountry,
            ["with_original_language"] = _options.WithOriginalLanguage,
            ["with_release_type"] = _options.WithReleaseType.ToString(),
            ["with_runtime.gte"] = _options.RuntimeGte.ToString(),
            ["with_runtime.lte"] = _options.RuntimeLte.ToString(),
            ["page"] = page.ToString()
        };

        if (request.ReleaseDateGte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "ReleaseDateGte {Value}", request.ReleaseDateGte);
            query["release_date.gte"] = request.ReleaseDateGte.Value.ToString("yyyy-MM-dd");
        }

        if (request.ReleaseDateLte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "ReleaseDateLte {Value}", request.ReleaseDateLte);
            query["release_date.lte"] = request.ReleaseDateLte.Value.ToString("yyyy-MM-dd");
        }

        if (request.VoteAverageGte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "VoteAverageGte {Value}", request.VoteAverageGte);
            query["vote_average.gte"] = request.VoteAverageGte.Value.ToString("0.0##");
        }

        if (request.VoteAverageLte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "VoteAverageLte {Value}", request.VoteAverageLte);
            query["vote_average.lte"] = request.VoteAverageLte.Value.ToString("0.0##");
        }

        if (request.VoteCountGte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "VoteCountGte {Value}", request.VoteCountGte);
            query["vote_count.gte"] = request.VoteCountGte.Value.ToString();
        }

        if (request.VoteCountLte.HasValue)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "VoteCountLte {Value}", request.VoteCountLte);
            query["vote_count.lte"] = request.VoteCountLte.Value.ToString();
        }

        if (request.WithCast.Count > 0)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "WithCast count={Count} List={CastList}", request.WithCast.Count, string.Join(',', request.WithCast));
            query["with_cast"] = string.Join('|', request.WithCast);
        }

        if (request.WithGenres.Count > 0)
        {
            _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "WithGenres count={Count} List={GenreList}", request.WithGenres.Count, string.Join(',', request.WithGenres));
            query["with_genres"] = string.Join('|', request.WithGenres.Select(g => (int)g));
        }

        _logger.Debug<TmdbClient>(nameof(BuildDiscoverQuery), "Return {@Query}", query);
        return query;
    }

    private async Task<Result<T>> GetAsync<T>(
        string path,
        Dictionary<string, string?>? query,
        CancellationToken cancellationToken)
    {
        _logger.Debug<TmdbClient>(nameof(GetAsync), "Enter path={Path} query={@Query}", path, query);
        var url = BuildUrl(path, query);
        _logger.Debug<TmdbClient>(nameof(GetAsync), "HTTP GET {Url}", url);
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (_options.ReadAccessToken.HasValue())
        {
            //_logger.Debug<TmdbClient>(nameof(GetAsync), "ReadAccessToken - set bearer token");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ReadAccessToken);
        }

        try
        {
            var response = await _httpClient.SendAsync(request, cancellationToken);
            _logger.Debug<TmdbClient>(nameof(GetAsync), "HTTP status={StatusCode}", (int)response.StatusCode);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.Debug<TmdbClient>(nameof(GetAsync), "Return NotFound for path={Path}", path);
                return Result<T>.Fail(DomainErrors.NotFound(path));
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.Debug<TmdbClient>(nameof(GetAsync), "Return failure for path={Path} reason={Reason}", path, response.ReasonPhrase);
                return Result<T>.Fail(DomainErrors.ExternalServiceFailure(nameof(TmdbClient), response.ReasonPhrase));
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.Debug<TmdbClient>(nameof(GetAsync), "Response length={Length}", content.Length);
            var deserialized = JsonSerializer.Deserialize<T>(content, _jsonOptions);
            if (deserialized is null)
            {
                _logger.Debug<TmdbClient>(nameof(GetAsync), "Return deserialization failure type={Type}", typeof(T).Name);
                return Result<T>.Fail(DomainErrors.DeserializationFailure(typeof(T).Name));
            }

            _logger.Debug<TmdbClient>(nameof(GetAsync), "Return success type={Type}", typeof(T).Name);
            return Result<T>.Ok(deserialized);
        }
        catch (Exception ex)
        {
            _logger.Error<TmdbClient>(ex, nameof(GetAsync), "Exception during HTTP call");
            return Result<T>.Fail(DomainErrors.ExternalServiceFailure(nameof(TmdbClient), ex.Message));
        }
    }

    private string BuildUrl(string path, Dictionary<string, string?>? query)
    {
        //_logger.Debug<TmdbClient>(nameof(BuildUrl), "Enter path={Path} query={@Query}", path, query);
        var uri = new StringBuilder();
        uri.Append(_options.BaseUrl.TrimEnd('/'));
        uri.Append(path.StartsWith('/') ? path : $"/{path}");

        var queryString = new List<string>();
        if (query is not null)
        {
            //_logger.Debug<TmdbClient>(nameof(BuildUrl), "iterate query params");
            foreach (var (key, value) in query)
            {
                //_logger.Debug<TmdbClient>(nameof(BuildUrl), "foreach param {Key}={Value}", key, value);
                if (value.HasValue())
                {
                    //_logger.Debug<TmdbClient>(nameof(BuildUrl), "add param {Key}", key);
                    queryString.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value!)}");
                }
            }
        }

        if (_options.ApiKey.HasValue())
        {
            //_logger.Debug<TmdbClient>(nameof(BuildUrl), "Entering if(ApiKey.HasValue) - add api_key");
            queryString.Add($"api_key={Uri.EscapeDataString(_options.ApiKey)}");
        }

        if (queryString.Count > 0)
        {
            //_logger.Debug<TmdbClient>(nameof(BuildUrl), "queryString.Count>0 count={Count}", queryString.Count);
            uri.Append('?');
            uri.Append(string.Join('&', queryString));
        }

        var result = uri.ToString();
        //_logger.Debug<TmdbClient>(nameof(BuildUrl), "Return {Url}", result);
        return result;
    }

    private Result<Movie> MapMovie(TmdbMovieDetails source)
    {
        var idResult = MovieId.Create(source.Id);
        if (idResult.IsFailure)
        {
            return Result<Movie>.Fail(idResult.Error);
        }

        var titleResult = MovieTitle.Create(source.Title);
        if (titleResult.IsFailure)
        {
            return Result<Movie>.Fail(titleResult.Error);
        }

        var languageResult = LanguageCode.Create(source.OriginalLanguage);
        if (languageResult.IsFailure)
        {
            return Result<Movie>.Fail(languageResult.Error);
        }

        var overviewResult = MovieOverview.CreateOptional(source.Overview);
        var homepageResult = UrlValue.CreateOptional(source.Homepage);
        var releaseDateResult = ParseReleaseDate(source.ReleaseDate);
        var runtimeResult = RuntimeMinutes.CreateOptional(source.Runtime);
        var taglineResult = Tagline.CreateOptional(source.Tagline);
        var voteAverageResult = VoteAverage.CreateOptional(source.VoteAverage);
        var voteCountResult = VoteCount.CreateOptional(source.VoteCount);
        var popularityResult = PopularityScore.CreateOptional(source.Popularity);
        var budgetResult = MoneyAmount.CreateOptional(source.Budget);
        var posterResult = ImagePath.CreateOptional(source.PosterPath);
        var revenueResult = MoneyAmount.CreateOptional(source.Revenue);

        if (overviewResult.IsFailure) return Result<Movie>.Fail(overviewResult.Error);
        if (homepageResult.IsFailure) return Result<Movie>.Fail(homepageResult.Error);
        if (releaseDateResult.IsFailure) return Result<Movie>.Fail(releaseDateResult.Error);
        if (runtimeResult.IsFailure) return Result<Movie>.Fail(runtimeResult.Error);
        if (taglineResult.IsFailure) return Result<Movie>.Fail(taglineResult.Error);
        if (voteAverageResult.IsFailure) return Result<Movie>.Fail(voteAverageResult.Error);
        if (voteCountResult.IsFailure) return Result<Movie>.Fail(voteCountResult.Error);
        if (popularityResult.IsFailure) return Result<Movie>.Fail(popularityResult.Error);
        if (budgetResult.IsFailure) return Result<Movie>.Fail(budgetResult.Error);
        if (posterResult.IsFailure) return Result<Movie>.Fail(posterResult.Error);
        if (revenueResult.IsFailure) return Result<Movie>.Fail(revenueResult.Error);

        var imdbIdResult = ImdbId.CreateOptional(source.ImdbId);
        var originalCountryRaw = source.ProductionCountries?.FirstOrDefault()?.Iso3166_1;
        var originalCountryResult = OriginalCountry.CreateOptional(originalCountryRaw);
        if (imdbIdResult.IsFailure) return Result<Movie>.Fail(imdbIdResult.Error);
        if (originalCountryResult.IsFailure) return Result<Movie>.Fail(originalCountryResult.Error);

        return Movie.Create(
            idResult.Value!,
            titleResult.Value!,
            overviewResult.Value,
            homepageResult.Value,
            releaseDateResult.Value,
            runtimeResult.Value,
            taglineResult.Value,
            voteAverageResult.Value,
            voteCountResult.Value,
            popularityResult.Value,
            languageResult.Value!,
            budgetResult.Value,
            posterResult.Value,
            revenueResult.Value,
            imdbIdResult.Value,
            originalCountryResult.Value);
    }
    private Result<Person> MapPerson(TmdbPersonDetails source)
    {
        var idResult = PersonId.Create(source.Id);
        if (idResult.IsFailure) return Result<Person>.Fail(idResult.Error);

        var nameResult = PersonName.Create(source.Name);
        if (nameResult.IsFailure) return Result<Person>.Fail(nameResult.Error);

        var popularityResult = PopularityScore.CreateOptional(source.Popularity);
        if (popularityResult.IsFailure) return Result<Person>.Fail(popularityResult.Error);

        var profileResult = ImagePath.CreateOptional(source.ProfilePath);
        if (profileResult.IsFailure) return Result<Person>.Fail(profileResult.Error);

        var gender = Enum.IsDefined(typeof(Gender), source.Gender)
            ? (Gender)source.Gender
            : Gender.Unknown;

        var biographyResult = Biography.Create(source.Biography);
        if (biographyResult.IsFailure) return Result<Person>.Fail(biographyResult.Error);

        var birthdayResult = ParseBirthday(source.Birthday);
        if (birthdayResult.IsFailure) return Result<Person>.Fail(birthdayResult.Error);

        var deathdayResult = ParseDeathday(source.Deathday);
        if (deathdayResult.IsFailure) return Result<Person>.Fail(deathdayResult.Error);

        var imdbIdResult = ImdbId.CreateOptional(source.ImdbId);
        if (imdbIdResult.IsFailure) return Result<Person>.Fail(imdbIdResult.Error);
        
        var placeOfBirthResult = PlaceOfBirth.Create(source.PlaceOfBirth);
        if (placeOfBirthResult.IsFailure) return Result<Person>.Fail(placeOfBirthResult.Error);

        var department = PersonMapper.MapDepartment(source.Department, null);

        return Person.Create(
            idResult.Value!,
            nameResult.Value!,
            gender,
            popularityResult.Value,
            profileResult.Value,
            biographyResult.Value!,
            birthdayResult.Value!,
            deathdayResult.Value!,
            imdbIdResult.Value!,
            placeOfBirthResult.Value!,
            department
           );
    }
    private Result<Birthday?> ParseBirthday(string? date)
    {
        if (date.MissingValue())
        {
            return Result<Birthday?>.Ok(null);
        }

        return DateOnly.TryParse(date, out var parsed)
            ? Birthday.CreateOptional(parsed)
            : Result<Birthday?>.Fail(DomainErrors.InvalidValue(nameof(Birthday)));
    }
    private Result<Deathday?> ParseDeathday(string? date)
    {
        if (date.MissingValue())
        {
            return Result<Deathday?>.Ok(null);
        }

        return DateOnly.TryParse(date, out var parsed)
            ? Deathday.CreateOptional(parsed)
            : Result<Deathday?>.Fail(DomainErrors.InvalidValue(nameof(Deathday)));
    }

    private Result<MovieCreditModel> MapCastMember(TmdbCastMember member)
    {
        var idResult = PersonId.Create(member.Id);
        if (idResult.IsFailure) return Result<MovieCreditModel>.Fail(idResult.Error);

        var nameResult = PersonName.Create(member.Name);
        if (nameResult.IsFailure) return Result<MovieCreditModel>.Fail(nameResult.Error);

        var creditResult = CreditId.Create(member.CreditId);
        if (creditResult.IsFailure) return Result<MovieCreditModel>.Fail(creditResult.Error);

        var popularityResult = PopularityScore.CreateOptional(member.Popularity);
        var profileResult = ImagePath.CreateOptional(member.ProfilePath);
        var characterResult = CharacterName.CreateOptional(member.Character);

        if (popularityResult.IsFailure) return Result<MovieCreditModel>.Fail(popularityResult.Error);
        if (profileResult.IsFailure) return Result<MovieCreditModel>.Fail(profileResult.Error);
        if (characterResult.IsFailure) return Result<MovieCreditModel>.Fail(characterResult.Error);

        var department = PersonMapper.MapDepartment(member.Department, null);
        var gender = PersonMapper.MapGender(member.Gender);

        return MovieCreditModel.Create(
            idResult.Value!,
            gender,
            nameResult.Value!,
            popularityResult.Value,
            profileResult.Value,
            characterResult.Value,
            creditResult.Value!,
            department);
    }

    private Result<MovieCreditModel> MapCrewMember(TmdbCrewMember member)
    {
        var idResult = PersonId.Create(member.Id);
        if (idResult.IsFailure) return Result<MovieCreditModel>.Fail(idResult.Error);

        var nameResult = PersonName.Create(member.Name);
        if (nameResult.IsFailure) return Result<MovieCreditModel>.Fail(nameResult.Error);

        var creditResult = CreditId.Create(member.CreditId);
        if (creditResult.IsFailure) return Result<MovieCreditModel>.Fail(creditResult.Error);

        var popularityResult = PopularityScore.CreateOptional(member.Popularity);
        var profileResult = ImagePath.CreateOptional(member.ProfilePath);

        if (popularityResult.IsFailure) return Result<MovieCreditModel>.Fail(popularityResult.Error);
        if (profileResult.IsFailure) return Result<MovieCreditModel>.Fail(profileResult.Error);

        var gender = PersonMapper.MapGender(member.Gender);

        var department = member.Job?.ToLowerInvariant() switch
        {
            "director" => DepartmentType.Directing,
            "producer" => DepartmentType.Production,
            "executive producer" => DepartmentType.Production,
            "writer" => DepartmentType.Writing,
            _ => DepartmentType.None
        };

        return MovieCreditModel.Create(
            idResult.Value!,
            gender,
            nameResult.Value!,
            popularityResult.Value,
            profileResult.Value,
            null,
            creditResult.Value!,
            department);
    }

    private Result<PersonImageModel> MapPersonImage(TmdbPersonImage image)
    {
        var imageSizeResult = ImageSize.Create(image.Width, image.Height);
        if (imageSizeResult.IsFailure) return Result<PersonImageModel>.Fail(imageSizeResult.Error);

        var pathResult = ImagePath.CreateOptional(image.FilePath);
        if (pathResult.IsFailure || pathResult.Value is null)
        {
            return Result<PersonImageModel>.Fail(pathResult.Error);
        }

        return PersonImageModel.Create(imageSizeResult.Value!, pathResult.Value);
    }

    private Result<MovieReview> MapMovieReview(MovieId movieId, TmdbMovieReview review)
    {
        var authorName = review.Author.HasValue()
            ? review.Author
            : review.AuthorDetails?.Username;

        var idResult = ReviewId.Create(review.Id);
        if (idResult.IsFailure) return Result<MovieReview>.Fail(idResult.Error);

        var authorResult = ReviewAuthor.Create(authorName);
        if (authorResult.IsFailure) return Result<MovieReview>.Fail(authorResult.Error);

        var contentResult = ReviewContent.Create(review.Content);
        if (contentResult.IsFailure) return Result<MovieReview>.Fail(contentResult.Error);

        var ratingResult = RatingScore.CreateOptional(review.AuthorDetails?.Rating);
        if (ratingResult.IsFailure) return Result<MovieReview>.Fail(ratingResult.Error);

        return MovieReview.Create(
            idResult.Value!,
            movieId,
            authorResult.Value!,
            ratingResult.Value,
            contentResult.Value!);
    }

    private Result<ReviewDetailsModel> MapReviewDetails(TmdbReviewDetails details)
    {
        var idResult = ReviewId.Create(details.Id);
        if (idResult.IsFailure) return Result<ReviewDetailsModel>.Fail(idResult.Error);

        var urlResult = UrlValue.CreateOptional(details.Url);
        if (urlResult.IsFailure || urlResult.Value is null)
        {
            return Result<ReviewDetailsModel>.Fail(urlResult.Error);
        }

        var avatarResult = ImagePath.CreateOptional(details.AuthorDetails?.AvatarPath);
        if (avatarResult.IsFailure)
        {
            return Result<ReviewDetailsModel>.Fail(avatarResult.Error);
        }

        return ReviewDetailsModel.Create(idResult.Value!, avatarResult.Value, urlResult.Value);
    }

    private Result<ReleaseDate?> ParseReleaseDate(string? date)
    {
        if (date.MissingValue())
        {
            return Result<ReleaseDate?>.Ok(null);
        }

        return DateOnly.TryParse(date, out var parsed)
            ? ReleaseDate.CreateOptional(parsed)
            : Result<ReleaseDate?>.Fail(DomainErrors.InvalidValue(nameof(ReleaseDate)));
    }

    private Result<Movie> MapSearchMovie(TmdbSearchMovie source)
    {
        var idResult = MovieId.Create(source.Id);
        if (idResult.IsFailure)
        {
            return Result<Movie>.Fail(idResult.Error);
        }

        var titleResult = MovieTitle.Create(source.Title);
        if (titleResult.IsFailure)
        {
            return Result<Movie>.Fail(titleResult.Error);
        }

        var languageResult = LanguageCode.Create(source.OriginalLanguage);
        if (languageResult.IsFailure)
        {
            return Result<Movie>.Fail(languageResult.Error);
        }

        var overviewResult = MovieOverview.CreateOptional(source.Overview);
        var releaseDateResult = ParseReleaseDate(source.ReleaseDate);
        var voteAverageResult = VoteAverage.CreateOptional(source.VoteAverage);
        var voteCountResult = VoteCount.CreateOptional(source.VoteCount);
        var popularityResult = PopularityScore.CreateOptional(source.Popularity);
        var posterResult = ImagePath.CreateOptional(source.PosterPath);

        if (overviewResult.IsFailure) return Result<Movie>.Fail(overviewResult.Error);
        if (releaseDateResult.IsFailure) return Result<Movie>.Fail(releaseDateResult.Error);
        if (voteAverageResult.IsFailure) return Result<Movie>.Fail(voteAverageResult.Error);
        if (voteCountResult.IsFailure) return Result<Movie>.Fail(voteCountResult.Error);
        if (popularityResult.IsFailure) return Result<Movie>.Fail(popularityResult.Error);
        if (posterResult.IsFailure) return Result<Movie>.Fail(posterResult.Error);

        return Movie.Create(
            idResult.Value!,
            titleResult.Value!,
            overviewResult.Value,
            null, // homepage not available in search results
            releaseDateResult.Value,
            null, // runtime not available in search results
            null, // tagline not available in search results
            voteAverageResult.Value,
            voteCountResult.Value,
            popularityResult.Value,
            languageResult.Value!,
            null, // budget not available in search results
            posterResult.Value,
            null, // revenue not available in search results
            null, // imdb not available in search results,
            null  // language not available in search results,
            ); 
    }

}
