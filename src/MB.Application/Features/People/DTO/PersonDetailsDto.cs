using MB.Domain.Enums;


namespace MB.Application.Features.People.DTO;

public sealed record PersonDetailsDto(
    int Id,
    string? Name,
    string? Biography,

    string? Birthday,
    string? Deathday,

    Gender? Gender,

    string? Homepage,

    string? ImdbId,

    string? PlaceOfBirth,
    double? Popularity,
    string? ProfilePath
    );
