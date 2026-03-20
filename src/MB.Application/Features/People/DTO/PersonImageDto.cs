namespace MB.Application.Features.People.DTO;

public sealed record PersonImageDto(
    int Width,
    int Height,
    string filePath);
