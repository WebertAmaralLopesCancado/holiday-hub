namespace HolidayHub.Api.Contracts;

public sealed record CreateHolidayRequest(
    string Name,
    DateOnly Date,
    string? Description,
    string? Legislation,
    string? Type);
