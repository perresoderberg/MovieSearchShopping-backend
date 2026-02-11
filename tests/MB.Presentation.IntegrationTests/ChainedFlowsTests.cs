using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using MB.Application.Features.Movies.Cast;
using MB.Application.Features.Movies.Reviews;
using MB.Application.Features.People.Images;
using MB.Application.Features.People.Movies;
using MB.Application.Features.Reviews.Details;
using MB.Presentation.IntegrationTests.Fixtures;

namespace MB.Presentation.IntegrationTests;

/// <summary>
/// Integration tests for chained endpoint flows to verify ID consistency across endpoints.
/// </summary>
[Collection(nameof(SqliteDbCollection))]
public class ChainedFlowsTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly SqliteDbCollectionFixture _fixture;
    private readonly JsonSerializerOptions _jsonOptions;

    public ChainedFlowsTests(SqliteDbCollectionFixture fixture)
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
    public async Task CastToPersonMovies_ShouldReturnConsistentData()
    {
        // Arrange: Movie 597 (Titanic)
        var movieId = 597;

        // Act 1: Get cast for Titanic
        var castResponse = await _client.GetAsync($"/api/movies/{movieId}/cast?api-version=1.0");

        // Assert 1: Cast endpoint returns 200 and contains personIds
        castResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var castResult = await castResponse.Content.ReadFromJsonAsync<MovieCastResponse>(_jsonOptions);
        castResult.Should().NotBeNull();
        castResult!.Cast.Should().NotBeEmpty();
        castResult.Cast.Should().HaveCountGreaterThan(0);

        var firstPersonId = castResult.Cast.First().Id;
        firstPersonId.Should().BeOneOf(6193, 204); // Leonardo DiCaprio or Kate Winslet

        // Act 2: Get movies for that person
        var personMoviesResponse = await _client.GetAsync($"/api/people/{firstPersonId}/movies?api-version=1.0");

        // Assert 2: Person movies endpoint returns 200 and includes the original movie
        personMoviesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var personMoviesResult = await personMoviesResponse.Content.ReadFromJsonAsync<PersonMoviesResponse>(_jsonOptions);
        personMoviesResult.Should().NotBeNull();
        personMoviesResult!.Movies.Should().NotBeEmpty();
        
        // The person should be in the original movie
        List<int> movieIds = [.. personMoviesResult.Movies.Select(m => m.Id)];
        movieIds.Should().Contain(movieId, "because the person was in the cast of this movie");
    }

    [Fact]
    public async Task ReviewsToReviewDetails_ShouldReturnConsistentData()
    {
        // Arrange: Movie 597 (Titanic) has reviews
        var movieId = 597;

        // Act 1: Get reviews for Titanic
        var reviewsResponse = await _client.GetAsync($"/api/movies/{movieId}/reviews?api-version=1.0");

        // Assert 1: Reviews endpoint returns 200 and contains review IDs
        reviewsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var reviewsResult = await reviewsResponse.Content.ReadFromJsonAsync<MovieReviewsResponse>(_jsonOptions);
        reviewsResult.Should().NotBeNull();
        reviewsResult!.Reviews.Should().NotBeEmpty();
        reviewsResult.Reviews.Should().HaveCountGreaterThan(0);

        var firstReviewId = reviewsResult.Reviews.First().Id;
        firstReviewId.Should().NotBeNullOrEmpty();

        // Act 2: Get details for that review
        var reviewDetailsResponse = await _client.GetAsync($"/api/reviews/{firstReviewId}?api-version=1.0");

        // Assert 2: Review details endpoint returns 200 with matching review ID
        reviewDetailsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var reviewDetailsResult = await reviewDetailsResponse.Content.ReadFromJsonAsync<ReviewDetailsResponse>(_jsonOptions);
        reviewDetailsResult.Should().NotBeNull();
        reviewDetailsResult!.Id.Should().Be(firstReviewId);
        reviewDetailsResult.Url.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task PersonIdFromCast_ShouldReturnPersonImages()
    {
        // Arrange: Movie 597 (Titanic)
        var movieId = 597;

        // Act 1: Get cast
        var castResponse = await _client.GetAsync($"/api/movies/{movieId}/cast?api-version=1.0");
        castResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var castResult = await castResponse.Content.ReadFromJsonAsync<MovieCastResponse>(_jsonOptions);
        
        var leonardoId = castResult!.Cast.FirstOrDefault(c => c.Id == 6193)?.Id;
        leonardoId.Should().NotBeNull();

        // Act 2: Get images for Leonardo DiCaprio
        var imagesResponse = await _client.GetAsync($"/api/people/{leonardoId}/images?api-version=1.0");

        // Assert: Images endpoint returns 200 and contains images
        imagesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var imagesResult = await imagesResponse.Content.ReadFromJsonAsync<PersonImagesResponse>(_jsonOptions);
        imagesResult.Should().NotBeNull();
        imagesResult!.Images.Should().NotBeEmpty();
        imagesResult.Images.Should().HaveCountGreaterThan(0);
        imagesResult.Images.All(i => i.Height > 0 && i.Width > 0).Should().BeTrue();
    }

    [Fact]
    public async Task MultipleMovies_WithCast_ShouldMaintainRelationships()
    {
        // Arrange: Movie 550 (Fight Club)
        var fightClubId = 550;

        // Act 1: Get cast for Fight Club
        var castResponse = await _client.GetAsync($"/api/movies/{fightClubId}/cast?api-version=1.0");
        castResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var castResult = await castResponse.Content.ReadFromJsonAsync<MovieCastResponse>(_jsonOptions);
        
        castResult!.Cast.Should().NotBeEmpty();
        var bradPittId = castResult.Cast.FirstOrDefault(c => c.Name.Contains("Brad Pitt"))?.Id;
        bradPittId.Should().NotBeNull();

        // Act 2: Get movies for Brad Pitt
        var bradPittMoviesResponse = await _client.GetAsync($"/api/people/{bradPittId}/movies?api-version=1.0");
        bradPittMoviesResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var bradPittMoviesResult = await bradPittMoviesResponse.Content.ReadFromJsonAsync<PersonMoviesResponse>(_jsonOptions);

        // Assert: Brad Pitt should be in Fight Club
        bradPittMoviesResult!.Movies.Should().NotBeEmpty();
        List<int> movieIds = [.. bradPittMoviesResult.Movies.Select(m => m.Id)];
        movieIds.Should().Contain(fightClubId);
    }

    [Fact]
    public async Task NonExistentReview_ShouldReturn404()
    {
        // Arrange: Invalid review ID
        var invalidReviewId = "nonexistent-review-id-12345";

        // Act
        var response = await _client.GetAsync($"/api/reviews/{invalidReviewId}?api-version=1.0");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task NonExistentPerson_ShouldReturnEmptyMoviesList()
    {
        // Arrange: Invalid person ID
        var invalidPersonId = 99999999;

        // Act
        var response = await _client.GetAsync($"/api/people/{invalidPersonId}/movies?api-version=1.0");

        // Assert: Should return 200 with empty list (person exists but has no movies)
        // OR 404 if person doesn't exist - depends on your implementation
        // Based on FakeMovieExternalClient, it returns empty list
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PersonMoviesResponse>(_jsonOptions);
        result!.Movies.Should().BeEmpty();
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}
