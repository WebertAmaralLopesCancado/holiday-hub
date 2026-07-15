namespace HolidayHub.Application.Queries;

public sealed record HolidayQuery(
    int Page,
    int PageSize,
    string? NameFilter = null,
    DateOnly? DateFilter = null);
