using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using Microsoft.Extensions.Logging;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalHolidayApiClient(
    ExternalHolidayRawClient rawClient,
    HolidayDateResolver dateResolver,
    ILogger<ExternalHolidayApiClient> logger) : IExternalHolidayApiClient
{
    public async Task<IReadOnlyList<ResolvedHoliday>> GetResolvedHolidaysAsync(
        int syncYear,
        CancellationToken ct)
    {
        var rawHolidays = await rawClient.GetRawHolidaysAsync(ct);
        var resolvedHolidays = new List<ResolvedHoliday>(rawHolidays.Count);

        foreach (var rawHoliday in rawHolidays)
        {
            if (dateResolver.TryResolve(rawHoliday, syncYear, out var resolvedHoliday, out var reason))
            {
                resolvedHolidays.Add(resolvedHoliday);
                continue;
            }

            logger.LogWarning(
                "Holiday {HolidayTitle} was not resolved for sync year {SyncYear}: {Reason}.",
                rawHoliday.Title,
                syncYear,
                reason);
        }

        return resolvedHolidays;
    }
}
