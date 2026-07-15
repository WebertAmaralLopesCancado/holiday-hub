using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Queries;
using HolidayHub.Domain;
using HolidayHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HolidayHub.Infrastructure.Repositories;

public sealed class HolidayRepository(HolidayHubDbContext context) : IHolidayRepository
{
    public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) =>
        context.Holidays.SingleOrDefaultAsync(holiday => holiday.Id == id, ct);

    public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct) =>
        context.Holidays.SingleOrDefaultAsync(
            holiday => holiday.Date == date && holiday.Name == name,
            ct);

    public async Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct)
    {
        var holidays = ApplyFilters(context.Holidays.AsNoTracking(), query);
        var totalCount = await holidays.CountAsync(ct);
        var items = await holidays
            .OrderBy(holiday => holiday.Date)
            .ThenBy(holiday => holiday.Name)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Holiday>(items, totalCount, query.Page, query.PageSize);
    }

    public async Task AddAsync(Holiday holiday, CancellationToken ct)
    {
        context.Holidays.Add(holiday);
        await context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Holiday holiday, CancellationToken ct)
    {
        context.Holidays.Update(holiday);
        await context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Holiday holiday, CancellationToken ct)
    {
        context.Holidays.Remove(holiday);
        await context.SaveChangesAsync(ct);
    }

    private static IQueryable<Holiday> ApplyFilters(
        IQueryable<Holiday> holidays,
        HolidayQuery query)
    {
        if (query.NameFilter is not null)
        {
            holidays = holidays.Where(
                holiday => EF.Functions.Like(holiday.Name, $"%{query.NameFilter}%"));
        }

        if (query.DateFilter is not null)
        {
            holidays = holidays.Where(holiday => holiday.Date == query.DateFilter);
        }

        return holidays;
    }
}
