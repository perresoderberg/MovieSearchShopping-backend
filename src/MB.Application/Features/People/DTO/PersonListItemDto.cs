namespace MB.Application.Features.People.DTO;

public sealed record PersonListItemDto(
    int Id,
    string Name,
    int Gender,
    double? Popularity,
    string? ProfilePath);
