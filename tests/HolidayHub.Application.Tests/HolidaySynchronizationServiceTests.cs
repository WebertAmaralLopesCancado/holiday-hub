using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class HolidaySynchronizationServiceTests
{
    [Fact]
    public async Task SynchronizeAsyncAddsResolvedHolidayUsingExplicitYearAndCancellationToken()
    {
        var resolved = new ResolvedHoliday("Tiradentes", new DateOnly(2026, 4, 21), "Fonte", "Lei", "feriado");
        var repository = new FakeHolidayRepository();
        var externalClient = new FakeExternalHolidayApiClient(_ => [resolved]);
        var service = new HolidaySynchronizationService(repository, externalClient);
        using var cancellationSource = new CancellationTokenSource();

        var result = await service.SynchronizeAsync(2026, cancellationSource.Token);

        Assert.Equal(2026, externalClient.ReceivedSyncYear);
        Assert.Equal(cancellationSource.Token, externalClient.ReceivedCancellationToken);
        Assert.Equal((resolved.Date, resolved.Name), repository.LastNaturalKeyLookup);
        var added = Assert.Single(repository.Holidays);
        Assert.Equal(resolved.Name, added.Name);
        Assert.Equal(resolved.Date, added.Date);
        Assert.False(added.IsManuallyModified);
        Assert.Equal(cancellationSource.Token, repository.LastCancellationToken);
        Assert.Equal(new SynchronizationResult(1, 0, 0, 0), result);
    }

    [Fact]
    public async Task SynchronizeAsyncUpdatesDescriptiveFieldsForAutomaticHoliday()
    {
        var existing = new Holiday("Natal", new DateOnly(2026, 12, 25), "Antiga", "Lei antiga", "antigo");
        var repository = new FakeHolidayRepository(existing);
        var externalClient = new FakeExternalHolidayApiClient(_ =>
            [new ResolvedHoliday(existing.Name, existing.Date, "Nova", "Lei nova", "feriado")]);
        var service = new HolidaySynchronizationService(repository, externalClient);

        var result = await service.SynchronizeAsync(2026, default);

        Assert.Equal(1, repository.UpdateCallCount);
        Assert.Equal("Nova", existing.Description);
        Assert.Equal("Lei nova", existing.Legislation);
        Assert.Equal("feriado", existing.Type);
        Assert.False(existing.IsManuallyModified);
        Assert.Equal(new SynchronizationResult(0, 1, 0, 0), result);
    }

    [Fact]
    public async Task SynchronizeAsyncProtectsManuallyModifiedHoliday()
    {
        var existing = new Holiday("Natal", new DateOnly(2026, 12, 25), "Original");
        existing.UpdateManually(existing.Name, existing.Date, "Manual");
        var repository = new FakeHolidayRepository(existing);
        var externalClient = new FakeExternalHolidayApiClient(_ =>
            [new ResolvedHoliday(existing.Name, existing.Date, "Fonte", null, null)]);
        var service = new HolidaySynchronizationService(repository, externalClient);

        var result = await service.SynchronizeAsync(2026, default);

        Assert.Equal("Manual", existing.Description);
        Assert.Equal(0, repository.AddCallCount);
        Assert.Equal(0, repository.UpdateCallCount);
        Assert.Equal(new SynchronizationResult(0, 0, 1, 0), result);
    }

    [Fact]
    public async Task RepeatedSynchronizationForSameYearDoesNotInsertDuplicate()
    {
        var repository = new FakeHolidayRepository();
        var externalClient = new FakeExternalHolidayApiClient(_ =>
            [new ResolvedHoliday("Natal", new DateOnly(2026, 12, 25), null, null, null)]);
        var service = new HolidaySynchronizationService(repository, externalClient);

        await service.SynchronizeAsync(2026, default);
        var secondResult = await service.SynchronizeAsync(2026, default);

        Assert.Single(repository.Holidays);
        Assert.Equal(1, repository.AddCallCount);
        Assert.Equal(new SynchronizationResult(0, 1, 0, 0), secondResult);
    }

    [Fact]
    public async Task SynchronizationForNewYearAddsNewOccurrenceWithoutChangingPreviousYear()
    {
        var previous = new Holiday("Natal", new DateOnly(2026, 12, 25), "2026");
        var repository = new FakeHolidayRepository(previous);
        var externalClient = new FakeExternalHolidayApiClient(year =>
            [new ResolvedHoliday("Natal", new DateOnly(year, 12, 25), year.ToString(), null, null)]);
        var service = new HolidaySynchronizationService(repository, externalClient);

        var result = await service.SynchronizeAsync(2027, default);

        Assert.Equal(2, repository.Holidays.Count);
        Assert.Contains(repository.Holidays, holiday => holiday.Date == new DateOnly(2027, 12, 25));
        Assert.Equal("2026", previous.Description);
        Assert.Equal(new SynchronizationResult(1, 0, 0, 0), result);
    }

    private sealed class FakeExternalHolidayApiClient(
        Func<int, IReadOnlyList<ResolvedHoliday>> resolve) : IExternalHolidayApiClient
    {
        public int ReceivedSyncYear { get; private set; }

        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task<IReadOnlyList<ResolvedHoliday>> GetResolvedHolidaysAsync(int syncYear, CancellationToken ct)
        {
            ReceivedSyncYear = syncYear;
            ReceivedCancellationToken = ct;
            return Task.FromResult(resolve(syncYear));
        }
    }

    private sealed class FakeHolidayRepository(params Holiday[] holidays) : IHolidayRepository
    {
        public List<Holiday> Holidays { get; } = [.. holidays];

        public int AddCallCount { get; private set; }

        public int UpdateCallCount { get; private set; }

        public (DateOnly Date, string Name) LastNaturalKeyLookup { get; private set; }

        public CancellationToken LastCancellationToken { get; private set; }

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct)
        {
            LastNaturalKeyLookup = (date, name);
            LastCancellationToken = ct;
            return Task.FromResult(Holidays.SingleOrDefault(holiday => holiday.Date == date && holiday.Name == name));
        }

        public Task AddAsync(Holiday holiday, CancellationToken ct)
        {
            AddCallCount++;
            Holidays.Add(holiday);
            LastCancellationToken = ct;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Holiday holiday, CancellationToken ct)
        {
            UpdateCallCount++;
            LastCancellationToken = ct;
            return Task.CompletedTask;
        }

        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task DeleteAsync(Holiday holiday, CancellationToken ct) => throw new NotSupportedException();
    }
}
