using HolidayHub.Domain;

namespace HolidayHub.Api.Contracts;

public sealed record HolidayResponse(
    int Id,
    DateOnly Date,
    string Name,
    string? Description,
    string? Legislation,
    string? Type,
    bool IsManuallyModified)
{
    public static HolidayResponse FromDomain(Holiday holiday) =>
        new(
            holiday.Id,
            holiday.Date,
            holiday.Name,
            holiday.Description,
            holiday.Legislation,
            holiday.Type,
            holiday.IsManuallyModified);
}
