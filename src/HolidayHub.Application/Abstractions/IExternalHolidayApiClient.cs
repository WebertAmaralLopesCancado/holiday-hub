using HolidayHub.Application.Models;

namespace HolidayHub.Application.Abstractions;

public interface IExternalHolidayApiClient
{
    Task<IReadOnlyList<ResolvedHoliday>> GetResolvedHolidaysAsync(
        int syncYear,
        CancellationToken ct);
}
