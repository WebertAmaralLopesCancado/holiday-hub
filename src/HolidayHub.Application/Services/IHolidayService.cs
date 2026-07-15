using HolidayHub.Domain;

namespace HolidayHub.Application.Services;

public interface IHolidayService
{
    Task<Holiday> CreateAsync(
        string name,
        DateOnly date,
        string? description,
        string? legislation,
        string? type,
        CancellationToken ct);
}
