using HolidayHub.Application.Queries;
using HolidayHub.Domain;

namespace HolidayHub.Application.Abstractions;

public interface IHolidayRepository
{
    Task<Holiday?> GetByIdAsync(int id, CancellationToken ct);

    Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct);

    Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct);

    Task AddAsync(Holiday holiday, CancellationToken ct);

    Task UpdateAsync(Holiday holiday, CancellationToken ct);

    Task DeleteAsync(Holiday holiday, CancellationToken ct);
}
