using MB.Domain.ValueObjects.Movie;

namespace MB.Application.Interfaces.External;

public sealed record SearchByNameQuery(
    MovieTitle Title,
    int? Year);
