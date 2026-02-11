namespace MB.Infrastructure.Options;

public sealed class TmdbOptions
{
    public const string SectionName = "Tmdb";

    public string BaseUrl { get; init; } = "https://api.themoviedb.org/3";
    public string ReadAccessToken { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
    public string Language { get; init; } = "en-US";
    public string Region { get; init; } = "US";
    public bool IncludeAdult { get; init; } = false;
    public bool IncludeVideo { get; init; } = false;
    public string SortBy { get; init; } = "popularity.desc";
    public string WithOriginCountry { get; init; } = "US";
    public string WithOriginalLanguage { get; init; } = "en";
    public int WithReleaseType { get; init; } = 1;
    public int RuntimeGte { get; init; } = 70;
    public int RuntimeLte { get; init; } = 300;
    public int MaxSearchPages { get; init; } = 10;
    public int MaxConcurrentRequests { get; init; } = 5;
    public int MinVoteCount { get; init; } = 2000;
    public int CacheSeconds { get; init; } = 300;
}
