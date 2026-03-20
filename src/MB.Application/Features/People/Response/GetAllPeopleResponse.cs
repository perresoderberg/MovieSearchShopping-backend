using MB.Application.Features.People.DTO;

namespace MB.Application.Features.People.Response;

public sealed record GetAllPeopleResponse(
    IReadOnlyList<PersonListItemDto> Items,
    int TotalCount);
