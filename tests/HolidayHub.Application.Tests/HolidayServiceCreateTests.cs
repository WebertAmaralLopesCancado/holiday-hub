using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class HolidayServiceCreateTests
{
    [Fact]
    public async Task CreateAsyncRejectsEmptyNameWithoutAddingHoliday()
    {
        var repository = new FakeHolidayRepository();
        var service = new HolidayService(repository);

        var action = () => service.CreateAsync("", new DateOnly(2026, 1, 1), null, null, null, default);

        await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateAsyncRejectsExistingNaturalKeyWithoutAddingHoliday()
    {
        var existing = new Holiday("Confraternização Universal", new DateOnly(2026, 1, 1));
        var repository = new FakeHolidayRepository(existing);
        var service = new HolidayService(repository);

        var action = () => service.CreateAsync(
            existing.Name,
            existing.Date,
            null,
            null,
            null,
            default);

        await Assert.ThrowsAsync<HolidayNaturalKeyConflictException>(action);
        Assert.Equal(0, repository.AddCallCount);
    }

    [Fact]
    public async Task CreateAsyncAddsNewHolidayOnce()
    {
        var repository = new FakeHolidayRepository();
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        var holiday = await service.CreateAsync(
            "Tiradentes",
            new DateOnly(2026, 4, 21),
            "Herói nacional",
            "Lei",
            "feriado",
            cancellationSource.Token);

        Assert.Equal(1, repository.AddCallCount);
        Assert.Same(holiday, repository.AddedHoliday);
        Assert.Equal("Tiradentes", holiday.Name);
        Assert.Equal(new DateOnly(2026, 4, 21), holiday.Date);
        Assert.Equal("Herói nacional", holiday.Description);
        Assert.Equal("Lei", holiday.Legislation);
        Assert.Equal("feriado", holiday.Type);
        Assert.False(holiday.IsManuallyModified);
        Assert.Equal(cancellationSource.Token, repository.LastCancellationToken);
    }

    private sealed class FakeHolidayRepository(Holiday? existingHoliday = null) : IHolidayRepository
    {
        public int AddCallCount { get; private set; }

        public Holiday? AddedHoliday { get; private set; }

        public CancellationToken LastCancellationToken { get; private set; }

        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) =>
            Task.FromResult<Holiday?>(null);

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct)
        {
            LastCancellationToken = ct;
            return Task.FromResult(existingHoliday);
        }

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
            Task.FromResult(new PagedResult<Holiday>([], 0, query.Page, query.PageSize));

        public Task AddAsync(Holiday holiday, CancellationToken ct)
        {
            AddCallCount++;
            AddedHoliday = holiday;
            LastCancellationToken = ct;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Holiday holiday, CancellationToken ct) => Task.CompletedTask;

        public Task DeleteAsync(Holiday holiday, CancellationToken ct) => Task.CompletedTask;
    }
}
