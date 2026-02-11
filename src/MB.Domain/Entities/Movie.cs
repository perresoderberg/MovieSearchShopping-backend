using MB.Domain.Common;
using MB.Domain.ValueObjects;
using MB.Domain.ValueObjects.Movie;
using MB.Domain.ValueObjects.Person;

namespace MB.Domain.Entities;

public sealed record class Movie
{
    private Movie()
    {
        Id = null!;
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
        LanguageCode originalLanguage,
        MoneyAmount? budget,
        ImagePath? posterPath,
        MoneyAmount? revenue,
        ImdbId? imdbId = null,
        OriginalCountry? originalCountry = null)
    {
        if (id is null || title is null || originalLanguage is null)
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

    /// <summary>Updates this movie's details from another (e.g. from API). Used for upsert.</summary>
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
}
