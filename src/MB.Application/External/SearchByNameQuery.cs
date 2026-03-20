using MB.Domain.ValueObjects.Movie;

namespace MB.Application.External;

public sealed record SearchByNameQuery(
    MovieTitle Title,
    int? Year);
