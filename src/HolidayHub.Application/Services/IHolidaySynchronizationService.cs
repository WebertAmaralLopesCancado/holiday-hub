namespace HolidayHub.Application.Services;

public interface IHolidaySynchronizationService
{
    Task<SynchronizationResult> SynchronizeAsync(int syncYear, CancellationToken ct);
}
