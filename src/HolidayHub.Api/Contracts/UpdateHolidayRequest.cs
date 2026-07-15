namespace HolidayHub.Api.Contracts;

public sealed record UpdateHolidayRequest(
    string Name,
    DateOnly Date,
    string? Description,
    string? Legislation,
    string? Type);
