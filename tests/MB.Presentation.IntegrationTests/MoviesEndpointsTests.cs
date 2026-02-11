using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using MB.Application.Features.Movies.Cast;
using MB.Application.Features.Movies.Details;
using MB.Application.Features.Movies.Reviews;
using MB.Application.Features.Movies.Search;
using MB.Presentation.IntegrationTests.Fixtures;

namespace MB.Presentation.IntegrationTests;

/// <summary>
/// Integration tests for movies endpoints.
/// </summary>
[Collection(nameof(SqliteDbCollection))]
public class MoviesEndpointsTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly SqliteDbCollectionFixture _fixture;
    private readonly JsonSerializerOptions _jsonOptions;

    public MoviesEndpointsTests(SqliteDbCollectionFixture fixture)
    {
        _fixture = fixture;
        _fixture.ResetAndSeed(); // Reset DB before each test
        _factory = new CustomWebApplicationFactory(fixture);
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };
    }

    [Fact]
    public async Task GetMovieDetails_ValidId_ShouldReturn200WithDetails()
    {
        // Arrange
        var movieId = 597; // Titanic

        // Act
        var response = await _client.GetAsync($"/api/movies/{movieId}?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MovieDetailsResponse>(_jsonOptions);
        
        result.Should().NotBeNull();
        result!.Movie.Should().NotBeNull();
        result.Movie.Id.Should().Be(movieId);
        result.Movie.Title.Should().Be("Titanic");
        result.Movie.Overview.Should().NotBeNullOrEmpty();
        result.Movie.Runtime.Should().Be(194);
    }

    [Fact]
    public async Task GetMovieDetails_InvalidId_ShouldReturn404()
    {
        // Arrange
        var invalidMovieId = 99999999;

        // Act
        var response = await _client.GetAsync($"/api/movies/{invalidMovieId}?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchMovies_ByTitle_ShouldReturnMatchingMovies()
    {
        // Arrange
        var searchRequest = new SearchMoviesRequest(
            Title: "Titanic",
            Year: null,
            ReleaseDateGte: null,
            ReleaseDateLte: null,
            VoteAverageGte: null,
            VoteAverageLte: null,
            VoteCountGte: null,
            VoteCountLte: null,
            WithCast: null,
            WithGenres: null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/movies/search?api-version=1.0", searchRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<SearchMoviesResponse>();
        
        result.Should().NotBeNull();
        result!.Movies.Should().NotBeEmpty();
        result.Movies.Should().Contain(m => m.Title.Contains("Titanic"));
    }

    [Fact]
    public async Task SearchMovies_ByFilters_ShouldReturnMatchingMovies()
    {
        // Arrange
        var searchRequest = new SearchMoviesRequest(
            Title: null,
            Year: null,
            ReleaseDateGte: new DateOnly(1990, 1, 1),
            ReleaseDateLte: new DateOnly(2000, 12, 31),
            VoteAverageGte: 8.0m,
            VoteAverageLte: null,
            VoteCountGte: null,
            VoteCountLte: null,
            WithCast: null,
            WithGenres: null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/movies/search?api-version=1.0", searchRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<SearchMoviesResponse>();
        
        result.Should().NotBeNull();
        result!.Movies.Should().NotBeEmpty();
        result.Movies.All(m => m.VoteAverage >= 8.0m).Should().BeTrue();
    }

    [Fact]
    public async Task GetMovieCast_ValidId_ShouldReturn200WithCast()
    {
        // Arrange
        var movieId = 597; // Titanic

        // Act
        var response = await _client.GetAsync($"/api/movies/{movieId}/cast?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MovieCastResponse>(_jsonOptions);
        
        result.Should().NotBeNull();
        result!.Cast.Should().NotBeEmpty();
        result.Cast.Should().Contain(c => c.Name == "Leonardo DiCaprio");
        result.Cast.Should().Contain(c => c.Name == "Kate Winslet");
    }

    [Fact]
    public async Task GetMovieCast_MovieWithoutCast_ShouldReturn200WithEmptyList()
    {
        // Arrange
        var movieId = 13; // The Matrix (no cast data in test data)

        // Act
        var response = await _client.GetAsync($"/api/movies/{movieId}/cast?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MovieCastResponse>(_jsonOptions);
        
        result.Should().NotBeNull();
        result!.Cast.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMovieReviews_ValidId_ShouldReturn200WithReviews()
    {
        // Arrange
        var movieId = 597; // Titanic

        // Act
        var response = await _client.GetAsync($"/api/movies/{movieId}/reviews?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MovieReviewsResponse>(_jsonOptions);
        
        result.Should().NotBeNull();
        result!.Reviews.Should().NotBeEmpty();
        result.Reviews.Should().HaveCountGreaterThan(0);
        result.Reviews.All(r => !string.IsNullOrEmpty(r.Id)).Should().BeTrue();
    }

    [Fact]
    public async Task GetMovieReviews_MovieWithoutReviews_ShouldReturn200WithEmptyList()
    {
        // Arrange
        var movieId = 13; // The Matrix (no reviews in test data)

        // Act
        var response = await _client.GetAsync($"/api/movies/{movieId}/reviews?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MovieReviewsResponse>(_jsonOptions);
        
        result.Should().NotBeNull();
        result!.Reviews.Should().BeEmpty();
    }

    [Fact]
    public async Task ApiVersioning_WithoutApiVersion_ShouldReturnBadRequest()
    {
        // Arrange
        var movieId = 597;

        // Act - call without api-version query parameter
        var response = await _client.GetAsync($"/api/movies/{movieId}");

        // Assert - should fail because ApiVersionQueryStringMiddleware requires it
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task MultipleConcurrentRequests_ShouldNotInterfere()
    {
        // Arrange
        var movieIds = new[] { 597, 550, 13 };

        // Act - make multiple concurrent requests
        var tasks = movieIds.Select(id => 
            _client.GetAsync($"/api/movies/{id}?api-version=1.0")).ToArray();
        var responses = await Task.WhenAll(tasks);

        // Assert - all should succeed
        responses.All(r => r.StatusCode == HttpStatusCode.OK).Should().BeTrue();
        
        var results = await Task.WhenAll(
            responses.Select(r => r.Content.ReadFromJsonAsync<MovieDetailsResponse>(_jsonOptions)));
        
        results.All(r => r != null && r.Movie != null).Should().BeTrue();
        results.Select(r => r!.Movie.Id).Should().BeEquivalentTo(movieIds);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}
