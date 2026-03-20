using MB.Domain.Enums;

namespace MB.Application.External;

public sealed record SearchByFiltersQuery(
    DateOnly? ReleaseDateGte,
    DateOnly? ReleaseDateLte,
    decimal? VoteAverageGte,
    decimal? VoteAverageLte,
    int? VoteCountGte,
    int? VoteCountLte,
    IReadOnlyCollection<int> WithCast,
    IReadOnlyCollection<MovieGenreEnum> WithGenres);
