using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Domain;

namespace HolidayHub.Application.Services;

public sealed class HolidayService(IHolidayRepository repository) : IHolidayService
{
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
}
