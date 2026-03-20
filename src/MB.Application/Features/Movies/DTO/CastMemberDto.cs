using MB.Domain.Enums;

namespace MB.Application.Features.Movies.DTO;

public sealed record MovieCreditDto(
    int Id,
    Gender Gender,
    string Name,
    double Popularity,
    string? ProfilePath,
    string? Character,
    string CreditId,
    DepartmentType Department);
