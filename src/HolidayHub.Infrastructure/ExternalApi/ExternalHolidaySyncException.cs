namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalHolidaySyncException(string message, Exception innerException)
    : Exception(message, innerException);
