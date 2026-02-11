namespace MB.Application.Options;

public sealed class CachingOptions
{
    public const string SectionName = "Caching";

    public int MovieDetailsTtlSeconds { get; init; } = 300;
}

