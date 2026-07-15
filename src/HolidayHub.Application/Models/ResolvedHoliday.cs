namespace HolidayHub.Application.Models;

public sealed record ResolvedHoliday(
    string Name,
    DateOnly Date,
    string? Description,
    string? Legislation,
    string? Type);
