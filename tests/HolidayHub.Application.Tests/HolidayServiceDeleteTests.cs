using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class HolidayServiceDeleteTests
{
    [Fact]
    public async Task DeleteAsyncThrowsWhenHolidayDoesNotExistWithoutCallingRepositoryDelete()
    {
        var repository = new FakeHolidayRepository();
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        var action = () => service.DeleteAsync(99, cancellationSource.Token);

        var exception = await Assert.ThrowsAsync<HolidayNotFoundException>(action);
        Assert.Equal(99, exception.HolidayId);
        Assert.Equal(0, repository.DeleteCallCount);
        Assert.Equal(cancellationSource.Token, repository.LastGetCancellationToken);
    }

    [Fact]
    public async Task DeleteAsyncPassesExistingHolidayOnceAndSubsequentQueryReturnsNull()
    {
        var holiday = new Holiday("Natal", new DateOnly(2026, 12, 25));
        var repository = new FakeHolidayRepository(holiday);
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        await service.DeleteAsync(1, cancellationSource.Token);
        var result = await service.GetByIdAsync(1, cancellationSource.Token);

        Assert.Equal(1, repository.DeleteCallCount);
        Assert.Same(holiday, repository.DeletedHoliday);
        Assert.Null(result);
        Assert.Equal(cancellationSource.Token, repository.LastDeleteCancellationToken);
    }

    private sealed class FakeHolidayRepository(Holiday? holiday = null) : IHolidayRepository
    {
        private Holiday? _holiday = holiday;

        public int DeleteCallCount { get; private set; }

        public Holiday? DeletedHoliday { get; private set; }

        public CancellationToken LastGetCancellationToken { get; private set; }

        public CancellationToken LastDeleteCancellationToken { get; private set; }

        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct)
        {
            LastGetCancellationToken = ct;
            return Task.FromResult(_holiday);
        }

        public Task DeleteAsync(Holiday value, CancellationToken ct)
        {
            DeleteCallCount++;
            DeletedHoliday = value;
            LastDeleteCancellationToken = ct;
            _holiday = null;
            return Task.CompletedTask;
        }

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task AddAsync(Holiday value, CancellationToken ct) => throw new NotSupportedException();

        public Task UpdateAsync(Holiday value, CancellationToken ct) => throw new NotSupportedException();
    }
}
