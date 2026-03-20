using FluentAssertions;
using MB.Application.Cache;
using MB.Application.External;
using MB.Application.Features.Movies;
using MB.Application.Features.Movies.DTO;
using MB.Application.Features.Movies.Requests;
using MB.Application.Interfaces.Caching;
using MB.Application.Interfaces.External;
using MB.Application.Interfaces.Persistence;
using MB.Application.Interfaces.Services;
using MB.Application.Options;
using MB.Domain.Common;
using MB.Domain.Entities;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.PersonImage;
using MB.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace MB.Application.Tests.Services;

public class MovieDetailsServiceTests
{
    private readonly Mock<IExternalClient> _mockExternalClient;
    private readonly IApplicationDbContext _context;
    private readonly Mock<ICacheService> _mockCache;
    private readonly Mock<ILogger<MovieApplicationService>> _mockApplicationLogger;
    private readonly Mock<ILogger<MovieQueryService>> _mockQueryLogger;
    private readonly IOptions<CachingOptions> _cachingOptions;
    private readonly Mock<IMovieWriteRepository> _mockMovieWriteRepository;
    private readonly Mock<IMovieReadRepository> _mockMovieReadRepository;
    private readonly Mock<IPersonReadRepository> _mockPersonRepository;
    private readonly Mock<IMovieCommandService> _mockMovieCommandService;
    private readonly Mock<IMovieReviewRepository> _mockMovieReviewRepository;
    private readonly MovieApplicationService _movieApplicationService;
    private readonly MovieQueryService _movieQueryService;
    private readonly MovieCommandService _movieCommandService;

    public MovieDetailsServiceTests()
    {
        _mockExternalClient = new Mock<IExternalClient>();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        _mockCache = new Mock<ICacheService>();
        _mockApplicationLogger = new Mock<ILogger<MovieApplicationService>>();

        _cachingOptions = Microsoft.Extensions.Options.Options.Create(
            new CachingOptions { TtlSeconds = 300 });

        _mockMovieWriteRepository = new Mock<IMovieWriteRepository>();
        _mockPersonRepository = new Mock<IPersonReadRepository>();
        _mockMovieCommandService = new Mock<IMovieCommandService>();

        _movieApplicationService = new MovieApplicationService(
                _mockMovieReadRepository.Object,
                _mockMovieWriteRepository.Object,
                _mockMovieCommandService.Object,
                _mockCache.Object,
                _mockApplicationLogger.Object,
                _context
                );

        _movieQueryService = new MovieQueryService(
                _mockExternalClient.Object,
                _context,
                _mockQueryLogger.Object,
                _mockMovieWriteRepository.Object,
                _mockMovieReadRepository.Object,
                _mockCache.Object,
                _mockMovieCommandService.Object,
                _mockMovieReviewRepository.Object
                );
    }

    [Fact]
    public async Task GetDetailsAsync_CacheHit_ShouldReturnFromCacheWithoutCallingClient()
    {
        // Arrange
        var movieId = 597;
        var request = new MovieDetailsRequest(movieId);
        var expectedDto = CreateTestMovieDetailsDto(movieId);

        _mockCache
            .Setup(c => c.TryGetFromCache(
                It.IsAny<Result<CacheKey>>(),
                It.IsAny<MovieId>(),
                out It.Ref<MovieDetailsDto?>.IsAny))
            .Returns((Result<CacheKey> key, MovieId id, out MovieDetailsDto? value) =>
            {
                value = expectedDto;
                return true;
            });

        // Act
        var query = new MovieDetailsRequest(movieId);
        var result = await _movieApplicationService.HandleGetMovieDetailsAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Movie.Id.Should().Be(movieId);

        _mockExternalClient.Verify(
            c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()),
            Times.Never);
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
            .Setup(c => c.TryGetFromCache(
                It.IsAny<Result<CacheKey>>(),
                It.IsAny<MovieId>(),
                out nullDto))
            .Returns(false);

        var apiResult = new GetMovieDetailsResult(movie, Array.Empty<int>());

        _mockExternalClient
            .Setup(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetMovieDetailsResult>.Ok(apiResult));

        // Act
        var query = new MovieDetailsRequest(movieId);
        var result = await _movieApplicationService.HandleGetMovieDetailsAsync(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value!.Movie.Id.Should().Be(movieId);

        _mockExternalClient.Verify(
            c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _mockCache.Verify(
            c => c.SetCache(
                It.IsAny<CacheKey>(),
                It.IsAny<MovieDetailsDto>(),
                It.IsAny<object?>()),
            Times.Once);
    }

    [Fact]
    public async Task GetDetailsAsync_ClientReturnsFailure_ShouldReturnFailure()
    {
        // Arrange
        var movieId = 99999;
        var request = new MovieDetailsRequest(movieId);

        MovieDetailsDto? nullDto = null;

        _mockCache
            .Setup(c => c.TryGetFromCache(
                It.IsAny<Result<CacheKey>>(),
                It.IsAny<MovieId>(),
                out nullDto))
            .Returns(false);

        _mockExternalClient
            .Setup(c => c.GetMovieDetailsAsync(It.IsAny<MovieId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetMovieDetailsResult>.Fail(
                DomainErrors.NotFound(nameof(Movie))));

        // Act
        var query = new MovieDetailsRequest(movieId);
        var result = await _movieApplicationService.HandleGetMovieDetailsAsync(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ErrorCodes.NotFound);

        _mockCache.Verify(
            c => c.SetCache(
                It.IsAny<CacheKey>(),
                It.IsAny<MovieDetailsDto>(),
                It.IsAny<object?>()),
            Times.Never);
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
            Genres: [],
            RowVersion: [],
            LastModifiedUtc: DateTime.UtcNow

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

        return Movie.Create(
            id,
            title,
            overview,
            homepage,
            releaseDate,
            runtime,
            tagline,
            voteAverage,
            voteCount,
            popularity,
            language,
            budget,
            posterPath,
            revenue,
            imdbId: null,
            originalCountry: null).Value!;
    }
}
