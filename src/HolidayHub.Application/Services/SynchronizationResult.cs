namespace HolidayHub.Application.Services;

public sealed record SynchronizationResult(
    int InsertedCount,
    int UpdatedCount,
    int ProtectedCount,
    int UnresolvedCount);
