using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using HolidayHub.Application.Queries;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class PortsStructureTests
{
    [Fact]
    public void PortsCanBeImplementedByFake()
    {
        var fake = new FakePorts();

        Assert.IsAssignableFrom<IHolidayRepository>(fake);
        Assert.IsAssignableFrom<IExternalHolidayApiClient>(fake);
    }

    [Fact]
    public void QueryAndPagedResultExposeSpecifiedValues()
    {
        var dateFilter = new DateOnly(2026, 1, 1);
        var query = new HolidayQuery(2, 5, "Natal", dateFilter);
        IReadOnlyList<Holiday> items =
        [
            new Holiday("Natal", new DateOnly(2026, 12, 25))
        ];

        var result = new PagedResult<Holiday>(items, 6, 2, 5);

        Assert.Equal(2, query.Page);
        Assert.Equal(5, query.PageSize);
        Assert.Equal("Natal", query.NameFilter);
        Assert.Equal(dateFilter, query.DateFilter);
        Assert.Same(items, result.Items);
        Assert.Equal(6, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
    }

    [Fact]
    public void ResolvedHolidayExposesSpecifiedValues()
    {
        var date = new DateOnly(2026, 12, 25);

        var holiday = new ResolvedHoliday("Natal", date, "Descrição", "Lei", "feriado");

        Assert.Equal("Natal", holiday.Name);
        Assert.Equal(date, holiday.Date);
        Assert.Equal("Descrição", holiday.Description);
        Assert.Equal("Lei", holiday.Legislation);
        Assert.Equal("feriado", holiday.Type);
    }

    private sealed class FakePorts : IHolidayRepository, IExternalHolidayApiClient
    {
        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) =>
            Task.FromResult<Holiday?>(null);

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct) =>
            Task.FromResult<Holiday?>(null);

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
            Task.FromResult(new PagedResult<Holiday>([], 0, query.Page, query.PageSize));

        public Task AddAsync(Holiday holiday, CancellationToken ct) => Task.CompletedTask;

        public Task UpdateAsync(Holiday holiday, CancellationToken ct) => Task.CompletedTask;

        public Task DeleteAsync(Holiday holiday, CancellationToken ct) => Task.CompletedTask;

        public Task<IReadOnlyList<ResolvedHoliday>> GetResolvedHolidaysAsync(
            int syncYear,
            CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<ResolvedHoliday>>([]);
    }
}
