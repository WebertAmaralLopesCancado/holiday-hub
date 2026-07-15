using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Queries;
using HolidayHub.Domain;

namespace HolidayHub.Application.Services;

public sealed class HolidayService(IHolidayRepository repository) : IHolidayService
{
    public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) =>
        repository.GetByIdAsync(id, ct);

    public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
        repository.GetPagedAsync(query, ct);

    public async Task<Holiday> CreateAsync(
        string name,
        DateOnly date,
        string? description,
        string? legislation,
        string? type,
        CancellationToken ct)
    {
        var holiday = new Holiday(name, date, description, legislation, type);
        var existingHoliday = await repository.GetByNaturalKeyAsync(date, name, ct);

        if (existingHoliday is not null)
        {
            throw new HolidayNaturalKeyConflictException(date, name);
        }

        await repository.AddAsync(holiday, ct);

        return holiday;
    }

    public async Task<Holiday> UpdateAsync(
        int id,
        string name,
        DateOnly date,
        string? description,
        string? legislation,
        string? type,
        CancellationToken ct)
    {
        var holiday = await repository.GetByIdAsync(id, ct)
            ?? throw new HolidayNotFoundException(id);

        holiday.UpdateManually(name, date, description, legislation, type);
        await repository.UpdateAsync(holiday, ct);

        return holiday;
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var holiday = await repository.GetByIdAsync(id, ct)
            ?? throw new HolidayNotFoundException(id);

        await repository.DeleteAsync(holiday, ct);
    }
}
