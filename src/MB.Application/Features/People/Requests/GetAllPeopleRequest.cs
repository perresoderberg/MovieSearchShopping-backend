namespace MB.Application.Features.People.Requests;

public sealed record GetAllPeopleRequest(
    int PageNumber = 1,
    int PageSize = 20,
    string? SortBy = "Name",
    string SortDirection = "asc",
    string? Search = null);
