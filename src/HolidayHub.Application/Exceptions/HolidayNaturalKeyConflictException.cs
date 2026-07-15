namespace HolidayHub.Application.Exceptions;

public sealed class HolidayNaturalKeyConflictException(DateOnly date, string name)
    : Exception($"A holiday named '{name}' already exists on {date:yyyy-MM-dd}.");
