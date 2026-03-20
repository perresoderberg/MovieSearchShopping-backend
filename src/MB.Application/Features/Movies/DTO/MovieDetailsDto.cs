namespace MB.Application.Features.Movies.DTO;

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
    decimal? Budget,
    string? PosterPath,
    decimal? Revenue,
    string? ImdbId,
    string? OriginalCountry,
    IReadOnlyList<MovieGenreDto> Genres,
    byte[] RowVersion,
    DateTime? LastModifiedUtc);
