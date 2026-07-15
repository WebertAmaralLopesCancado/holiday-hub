using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using HolidayHub.Domain;

namespace HolidayHub.Application.Services;

public sealed class HolidaySynchronizationService(
    IHolidayRepository repository,
    IExternalHolidayApiClient externalClient) : IHolidaySynchronizationService
{
    public async Task<SynchronizationResult> SynchronizeAsync(
        int syncYear,
        CancellationToken ct)
    {
        var resolvedHolidays = await externalClient.GetResolvedHolidaysAsync(syncYear, ct);
        var inserted = 0;
        var updated = 0;
        var protectedCount = 0;

        foreach (var resolved in resolvedHolidays)
        {
            switch (await SynchronizeHolidayAsync(resolved, ct))
            {
                case SynchronizationAction.Inserted:
                    inserted++;
                    break;
                case SynchronizationAction.Updated:
                    updated++;
                    break;
                case SynchronizationAction.Protected:
                    protectedCount++;
                    break;
            }
        }

        return new SynchronizationResult(inserted, updated, protectedCount, 0);
    }

    private async Task<SynchronizationAction> SynchronizeHolidayAsync(
        ResolvedHoliday resolved,
        CancellationToken ct)
    {
        var existing = await repository.GetByNaturalKeyAsync(resolved.Date, resolved.Name, ct);

        if (existing is null)
        {
            var holiday = new Holiday(
                resolved.Name,
                resolved.Date,
                resolved.Description,
                resolved.Legislation,
                resolved.Type);
            await repository.AddAsync(holiday, ct);
            return SynchronizationAction.Inserted;
        }

        if (existing.IsManuallyModified)
        {
            return SynchronizationAction.Protected;
        }

        existing.Update(
            existing.Name,
            existing.Date,
            resolved.Description,
            resolved.Legislation,
            resolved.Type);
        await repository.UpdateAsync(existing, ct);
        return SynchronizationAction.Updated;
    }

    private enum SynchronizationAction
    {
        Inserted,
        Updated,
        Protected
    }
}
