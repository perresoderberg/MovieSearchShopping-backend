namespace MB.Application.Features.Movies.Requests;

public sealed record UpdateMovieRequest(
    int Id,
    string Title,
    string? Overview,
    DateOnly? ReleaseDate,
    int? Runtime,
    string? Tagline,
    decimal? VoteAverage,
    int? VoteCount,
    double? Popularity,
    decimal? Budget,
    decimal? Revenue
);
