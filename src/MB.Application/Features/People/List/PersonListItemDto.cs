namespace MB.Application.Features.People.List;

public sealed record PersonListItemDto(
    int Id,
    string Name,
    int Gender,
    double? Popularity,
    string? ProfilePath);
