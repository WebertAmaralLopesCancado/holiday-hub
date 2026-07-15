using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class HolidayServiceUpdateTests
{
    [Fact]
    public async Task UpdateAsyncThrowsWhenHolidayDoesNotExistWithoutPersisting()
    {
        var repository = new FakeHolidayRepository();
        var service = new HolidayService(repository);

        var action = () => service.UpdateAsync(
            99, "Natal", new DateOnly(2026, 12, 25), null, null, null, default);

        await Assert.ThrowsAsync<HolidayNotFoundException>(action);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task UpdateAsyncRejectsEmptyNameWithoutPersisting()
    {
        var repository = new FakeHolidayRepository(new Holiday("Natal", new DateOnly(2026, 12, 25)));
        var service = new HolidayService(repository);

        var action = () => service.UpdateAsync(
            1, "", new DateOnly(2026, 12, 25), null, null, null, default);

        await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task UpdateAsyncRejectsMissingDateWithoutPersisting()
    {
        var repository = new FakeHolidayRepository(new Holiday("Natal", new DateOnly(2026, 12, 25)));
        var service = new HolidayService(repository);

        var action = () => service.UpdateAsync(1, "Natal", default, null, null, null, default);

        await Assert.ThrowsAsync<ArgumentException>(action);
        Assert.Equal(0, repository.UpdateCallCount);
    }

    [Fact]
    public async Task UpdateAsyncAppliesChangesMarksManualModificationAndPropagatesCancellation()
    {
        var holiday = new Holiday("Natal", new DateOnly(2026, 12, 25));
        var repository = new FakeHolidayRepository(holiday);
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        var result = await service.UpdateAsync(
            1,
            "Natal Nacional",
            new DateOnly(2026, 12, 24),
            "Descrição",
            "Lei",
            "feriado",
            cancellationSource.Token);

        Assert.Same(holiday, result);
        Assert.Same(holiday, repository.UpdatedHoliday);
        Assert.Equal(1, repository.UpdateCallCount);
        Assert.Equal("Natal Nacional", holiday.Name);
        Assert.Equal(new DateOnly(2026, 12, 24), holiday.Date);
        Assert.Equal("Descrição", holiday.Description);
        Assert.Equal("Lei", holiday.Legislation);
        Assert.Equal("feriado", holiday.Type);
        Assert.True(holiday.IsManuallyModified);
        Assert.Equal(cancellationSource.Token, repository.LastCancellationToken);
    }

    private sealed class FakeHolidayRepository(Holiday? holiday = null) : IHolidayRepository
    {
        public int UpdateCallCount { get; private set; }

        public Holiday? UpdatedHoliday { get; private set; }

        public CancellationToken LastCancellationToken { get; private set; }

        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct)
        {
            LastCancellationToken = ct;
            return Task.FromResult(holiday);
        }

        public Task UpdateAsync(Holiday value, CancellationToken ct)
        {
            UpdateCallCount++;
            UpdatedHoliday = value;
            LastCancellationToken = ct;
            return Task.CompletedTask;
        }

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task AddAsync(Holiday value, CancellationToken ct) => throw new NotSupportedException();

        public Task DeleteAsync(Holiday value, CancellationToken ct) => throw new NotSupportedException();
    }
}
