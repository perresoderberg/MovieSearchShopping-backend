using FluentAssertions;
using MB.Application.Features.Movies.Common;
using MB.Application.Features.Movies.Details;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Options;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;
using MB.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace MB.Application.Tests.Services;

/// <summary>
/// Example application service tests - mocking dependencies (external client, cache).
/// </summary>
public class MovieDetailsServiceTests
{
    private readonly Mock<IMovieExternalClient> _mockClient;
    private readonly IApplicationDbContext _context;
    private readonly Mock<ICacheService> _mockCache;
    private readonly Mock<ILogger<MovieDetailsService>> _mockLogger;
    private readonly IOptions<CachingOptions> _cachingOptions;
    private readonly MovieDetailsService _sut;

    public MovieDetailsServiceTests()
    {
        _mockClient = new Mock<IMovieExternalClient>();
        var options = new DbContextOptionsBuilder<MovieDbContext>()
            .UseInMemoryDatabase(databaseName: "MovieDetailsServiceTests")
            .Options;
        _context = new MovieDbContext(options);
        _mockCache = new Mock<ICacheService>();
        _mockLogger = new Mock<ILogger<MovieDetailsService>>();
        _cachingOptions = Microsoft.Extensions.Options.Options.Create(new CachingOptions { MovieDetailsTtlSeconds = 300 });

        _sut = new MovieDetailsService(_mockClient.Object, _context, _mockCache.Object, _cachingOptions, _mockLogger.Object);
    }

    [Fact]
    public async Task GetDetailsAsync_CacheHit_ShouldReturnFromCacheWithoutCallingClient()
    {
        // Arrange
        var movieId = 597;
        var request = new MovieDetailsRequest(movieId);
        var expectedDto = CreateTestMovieDetailsDto(movieId);

        _mockCache
            .Setup(c => c.TryGetValue(It.IsAny<CacheKey>(), out It.Ref<MovieDetailsDto?>.IsAny))
            .Returns((CacheKey key, out MovieDetailsDto? value) =>
            {
                value = expectedDto;
                return true;
            });

        // Act
        var result = await _sut.GetDetailsAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Movie.Id.Should().Be(movieId);

        // Verify cache was checked but external client was NOT called
        _mockCache.Verify(c => c.TryGetValue(It.IsAny<CacheKey>(), out It.Ref<MovieDetailsDto?>.IsAny), Times.Once);
        _mockClient.Verify(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetDetailsAsync_CacheMiss_ShouldCallClientAndCacheResult()
    {
        // Arrange
        var movieId = 597;
        var request = new MovieDetailsRequest(movieId);
        var movie = CreateTestMovie(movieId);

        MovieDetailsDto? nullDto = null;
        _mockCache
            .Setup(c => c.TryGetValue(It.IsAny<CacheKey>(), out nullDto))
            .Returns(false);

        var getMovieDetailsResult = new GetMovieDetailsResult(movie, Array.Empty<int>());
        _mockClient
            .Setup(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetMovieDetailsResult>.Ok(getMovieDetailsResult));

        // Act
        var result = await _sut.GetDetailsAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Movie.Id.Should().Be(movieId);

        // Verify external client was called
        _mockClient.Verify(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()), Times.Once);

        // Verify result was cached
        _mockCache.Verify(c => c.Set(It.IsAny<CacheKey>(), It.IsAny<MovieDetailsDto>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public async Task GetDetailsAsync_ClientReturnsFailure_ShouldReturnFailure()
    {
        // Arrange
        var movieId = 99999;
        var request = new MovieDetailsRequest(movieId);

        MovieDetailsDto? nullDto = null;
        _mockCache
            .Setup(c => c.TryGetValue(It.IsAny<CacheKey>(), out nullDto))
            .Returns(false);

        _mockClient
            .Setup(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetMovieDetailsResult>.Fail(DomainErrors.NotFound(nameof(Movie))));

        // Act
        var result = await _sut.GetDetailsAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ErrorCodes.NotFound);
        
        // Verify cache was NOT updated on failure
        _mockCache.Verify(c => c.Set(It.IsAny<CacheKey>(), It.IsAny<MovieDetailsDto>(), It.IsAny<TimeSpan>()), Times.Never);
    }

    private static MovieDetailsDto CreateTestMovieDetailsDto(int movieId)
    {
        return new MovieDetailsDto(
            Id: movieId,
            Title: "Test Movie",
            Overview: "Test overview",
            Homepage: "https://test.com",
            ReleaseDate: "1997-12-19",
            Runtime: 120,
            Tagline: "Test tagline",
            VoteAverage: 8.5m,
            VoteCount: 1000,
            Popularity: 50.0,
            OriginalLanguage: "en",
            Budget: 1000000,
            PosterPath: "/test.jpg",
            Revenue: 5000000,
            ImdbId: null,
            OriginalCountry: null,
            Genres: []
        );
    }

    private static Movie CreateTestMovie(int movieId)
    {
        var id = MovieId.Create(movieId).Value!;
        var title = MovieTitle.Create("Test Movie").Value!;
        var overview = MovieOverview.CreateOptional("Test overview").Value;
        var homepage = UrlValue.CreateOptional("https://test.com").Value;
        var releaseDate = ReleaseDate.CreateOptional(new DateOnly(1997, 12, 19)).Value;
        var runtime = RuntimeMinutes.CreateOptional(120).Value;
        var tagline = Tagline.CreateOptional("Test tagline").Value;
        var voteAverage = VoteAverage.CreateOptional(8.5m).Value;
        var voteCount = VoteCount.CreateOptional(1000).Value;
        var popularity = PopularityScore.CreateOptional(50.0).Value;
        var language = LanguageCode.Create("en").Value!;
        var budget = MoneyAmount.CreateOptional(1000000L).Value;
        var posterPath = ImagePath.CreateOptional("/test.jpg").Value;
        var revenue = MoneyAmount.CreateOptional(5000000L).Value;

        return Movie.Create(id, title, overview, homepage, releaseDate, runtime, tagline,
            voteAverage, voteCount, popularity, language, budget, posterPath, revenue, imdbId: null, originalCountry: null).Value!;
    }
}
