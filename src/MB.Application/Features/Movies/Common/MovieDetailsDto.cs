namespace MB.Application.Features.Movies.Common;

public sealed record MovieDetailsDto(
    int Id,
    string? Title,
    string? Overview,
    string? Homepage,
    string? ReleaseDate,
    int? Runtime,
    string? Tagline,
    decimal? VoteAverage,
    int? VoteCount,
    double? Popularity,
    string OriginalLanguage,
    long? Budget,
    string? PosterPath,
    long? Revenue,
    string? ImdbId,
    string? OriginalCountry,
    IReadOnlyList<MovieGenreDto> Genres);
