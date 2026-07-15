namespace HolidayHub.Application.Exceptions;

public sealed class HolidayNotFoundException(int id)
    : Exception($"Holiday with id {id} was not found.")
{
    public int HolidayId { get; } = id;
}
