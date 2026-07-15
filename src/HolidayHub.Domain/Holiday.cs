namespace HolidayHub.Domain;

public sealed class Holiday
{
    public Holiday(
        string name,
        DateOnly date,
        string? description = null,
        string? legislation = null,
        string? type = null)
    {
        Validate(name, date);

        Name = name;
        Date = date;
        Description = description;
        Legislation = legislation;
        Type = type;
    }

    public int Id { get; private set; }

    public DateOnly Date { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public string? Legislation { get; private set; }

    public string? Type { get; private set; }

    public bool IsManuallyModified { get; private set; }

    public void Update(
        string name,
        DateOnly date,
        string? description = null,
        string? legislation = null,
        string? type = null)
    {
        Validate(name, date);

        Name = name;
        Date = date;
        Description = description;
        Legislation = legislation;
        Type = type;
    }

    public void UpdateManually(
        string name,
        DateOnly date,
        string? description = null,
        string? legislation = null,
        string? type = null)
    {
        Update(name, date, description, legislation, type);
        IsManuallyModified = true;
    }

    private static void Validate(string name, DateOnly date)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Holiday name is required.", nameof(name));
        }

        if (date == default)
        {
            throw new ArgumentException("Holiday date is required.", nameof(date));
        }
    }
}
