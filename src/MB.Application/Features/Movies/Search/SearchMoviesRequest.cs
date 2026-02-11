using MB.Domain.Enums;

namespace MB.Application.Features.Movies.Search;

public sealed record SearchMoviesRequest(
    string? Title,
    int? Year,
    DateOnly? ReleaseDateGte,
    DateOnly? ReleaseDateLte,
    decimal? VoteAverageGte,
    decimal? VoteAverageLte,
    int? VoteCountGte,
    int? VoteCountLte,
    IReadOnlyCollection<int>? WithCast,
    IReadOnlyCollection<MovieGenreEnum>? WithGenres);
