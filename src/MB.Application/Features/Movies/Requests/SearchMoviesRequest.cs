using MB.Domain.Enums;

namespace MB.Application.Features.Movies.Requests;

public sealed record SearchMoviesRequest(
    string? Title,
    int? Year = null,
    DateOnly? ReleaseDateGte = null,
    DateOnly? ReleaseDateLte = null,
    decimal? VoteAverageGte = null,
    decimal? VoteAverageLte = null,
    int? VoteCountGte = null,
    int? VoteCountLte = null,
    IReadOnlyCollection<int>? WithCast = null,
    IReadOnlyCollection<MovieGenreEnum>? WithGenres = null);
