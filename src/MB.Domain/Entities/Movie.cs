using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.PersonImage;

namespace MB.Domain.Entities;
public sealed record class Movie
{
    private Movie()
    {
        Id = default!;
        Title = null!;
        OriginalLanguage = null!;
    }

    private Movie(
        MovieId id,
        MovieTitle title,
        MovieOverview? overview,
        UrlValue? homepage,
        ReleaseDate? releaseDate,
        RuntimeMinutes? runtime,
        Tagline? tagline,
        VoteAverage? voteAverage,
        VoteCount? voteCount,
        PopularityScore? popularity,
        LanguageCode originalLanguage,
        MoneyAmount? budget,
        ImagePath? posterPath,
        MoneyAmount? revenue,
        ImdbId? imdbId,
        OriginalCountry? originalCountry)
    {
        Id = id;
        Title = title;
        Overview = overview;
        Homepage = homepage;
        ReleaseDate = releaseDate;
        Runtime = runtime;
        Tagline = tagline;
        VoteAverage = voteAverage;
        VoteCount = voteCount;
        Popularity = popularity;
        OriginalLanguage = originalLanguage;
        Budget = budget;
        PosterPath = posterPath;
        Revenue = revenue;
        ImdbId = imdbId;
        OriginalCountry = originalCountry;
    }

    private readonly List<MovieGenres> _movieGenres = [];
    public IReadOnlyCollection<MovieGenres> MovieGenres => _movieGenres;

    private readonly List<MoviePerson> _moviePeople = [];
    public IReadOnlyCollection<MoviePerson> MoviePeople => _moviePeople;

    private readonly List<MovieReview> _reviews = [];
    public IReadOnlyCollection<MovieReview> Reviews => _reviews;

    public MovieId Id { get; private set; }
    public MovieTitle Title { get; private set; }
    public MovieOverview? Overview { get; private set; }
    public UrlValue? Homepage { get; private set; }
    public ReleaseDate? ReleaseDate { get; private set; }
    public RuntimeMinutes? Runtime { get; private set; }
    public Tagline? Tagline { get; private set; }
    public VoteAverage? VoteAverage { get; private set; }
    public VoteCount? VoteCount { get; private set; }
    public PopularityScore? Popularity { get; private set; }
    public LanguageCode OriginalLanguage { get; private set; }
    public MoneyAmount? Budget { get; private set; }
    public ImagePath? PosterPath { get; private set; }
    public MoneyAmount? Revenue { get; private set; }
    public ImdbId? ImdbId { get; private set; }
    public OriginalCountry? OriginalCountry { get; private set; }
    public DateTime? LastModifiedUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = default!;

    public static Result<Movie> Create(
        MovieId id,
        MovieTitle title,
        MovieOverview? overview,
        UrlValue? homepage,
        ReleaseDate? releaseDate,
        RuntimeMinutes? runtime,
        Tagline? tagline,
        VoteAverage? voteAverage,
        VoteCount? voteCount,
        PopularityScore? popularity,
        LanguageCode? originalLanguage,
        MoneyAmount? budget,
        ImagePath? posterPath,
        MoneyAmount? revenue,
        ImdbId? imdbId,
        OriginalCountry? originalCountry)
    {
        if (id == default || title is null || originalLanguage is null)
        {
            return Result<Movie>.Fail(DomainErrors.NullValue(nameof(Movie)));
        }

        return Result<Movie>.Ok(new Movie(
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
            originalLanguage,
            budget,
            posterPath,
            revenue,
            imdbId,
            originalCountry));
    }

    public void UpdateFrom(Movie other)
    {
        if (other.Id != Id) return;
        Title = other.Title;
        Overview = other.Overview;
        Homepage = other.Homepage;
        ReleaseDate = other.ReleaseDate;
        Runtime = other.Runtime;
        Tagline = other.Tagline;
        VoteAverage = other.VoteAverage;
        VoteCount = other.VoteCount;
        Popularity = other.Popularity;
        OriginalLanguage = other.OriginalLanguage;
        Budget = other.Budget;
        PosterPath = other.PosterPath;
        Revenue = other.Revenue;
        ImdbId = other.ImdbId;
        OriginalCountry = other.OriginalCountry;
    }

    public Result UpdateEditableFields(
        string title,
        string? overview,
        DateOnly? releaseDate,
        int? runtime,
        string? tagline,
        decimal? voteAverage,
        int? voteCount,
        double? popularity,
        decimal? budget,
        decimal? revenue)
    {
        // Title (required)
        var titleResult = MovieTitle.Create(title);
        if (titleResult.IsFailure)
            return Result.Fail(titleResult.Error);

        Title = titleResult.Value!;

        // Overview
        var overviewResult = MovieOverview.CreateOptional(overview);
        if (overviewResult.IsFailure)
            return Result.Fail(overviewResult.Error);

        Overview = overviewResult.Value;

        // ReleaseDate
        var releaseDateResult = ReleaseDate.CreateOptional(releaseDate);
        if (releaseDateResult.IsFailure)
            return Result.Fail(releaseDateResult.Error);

        ReleaseDate = releaseDateResult.Value;

        // Runtime
        var runtimeResult = RuntimeMinutes.CreateOptional(runtime);
        if (runtimeResult.IsFailure)
            return Result.Fail(runtimeResult.Error);

        Runtime = runtimeResult.Value;

        // Tagline
        var taglineResult = Tagline.CreateOptional(tagline);
        if (taglineResult.IsFailure)
            return Result.Fail(taglineResult.Error);

        Tagline = taglineResult.Value;

        // VoteAverage
        var voteAverageResult = VoteAverage.CreateOptional(voteAverage);
        if (voteAverageResult.IsFailure)
            return Result.Fail(voteAverageResult.Error);

        VoteAverage = voteAverageResult.Value;

        // VoteCount
        var voteCountResult = VoteCount.CreateOptional(voteCount);
        if (voteCountResult.IsFailure)
            return Result.Fail(voteCountResult.Error);

        VoteCount = voteCountResult.Value;

        // Popularity
        var popularityResult = PopularityScore.CreateOptional(popularity);
        if (popularityResult.IsFailure)
            return Result.Fail(popularityResult.Error);

        Popularity = popularityResult.Value;

        // Budget
        var budgetResult = MoneyAmount.CreateOptional(budget);
        if (budgetResult.IsFailure)
            return Result.Fail(budgetResult.Error);

        Budget = budgetResult.Value;

        // Revenue
        var revenueResult = MoneyAmount.CreateOptional(revenue);
        if (revenueResult.IsFailure)
            return Result.Fail(revenueResult.Error);

        Revenue = revenueResult.Value;

        LastModifiedUtc = DateTime.UtcNow;

        return Result.Ok();
    }
    public void SetGenres(IEnumerable<int> genreIds)
    {
        var newGenreIds = genreIds
            .Where(x => x > 0)
            .Distinct()
            .ToHashSet();

        var existingGenreIds = _movieGenres
            .Select(x => x.GenreId)
            .ToHashSet();

        // remove old genres
        var toRemove = _movieGenres
            .Where(x => !newGenreIds.Contains(x.GenreId))
            .ToList();

        foreach (var item in toRemove)
            _movieGenres.Remove(item);

        // add new genres
        var toAdd = newGenreIds
            .Where(x => !existingGenreIds.Contains(x));

        foreach (var genreId in toAdd)
        {
            var result = Entities.MovieGenres.Create(Id, genreId);

            if (result.IsSuccess)
                _movieGenres.Add(result.Value!);
        }
    }
}
