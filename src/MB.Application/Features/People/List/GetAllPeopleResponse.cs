namespace MB.Application.Features.People.List;

public sealed record GetAllPeopleResponse(
    IReadOnlyList<PersonListItemDto> Items,
    int TotalCount);
