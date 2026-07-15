using HolidayHub.Domain;
using HolidayHub.Application.Queries;

namespace HolidayHub.Application.Services;

public interface IHolidayService
{
    Task<Holiday?> GetByIdAsync(int id, CancellationToken ct);

    Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct);

    Task<Holiday> CreateAsync(
        string name,
        DateOnly date,
        string? description,
        string? legislation,
        string? type,
        CancellationToken ct);

    Task<Holiday> UpdateAsync(
        int id,
        string name,
        DateOnly date,
        string? description,
        string? legislation,
        string? type,
        CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
}
