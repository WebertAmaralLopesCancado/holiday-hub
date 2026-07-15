using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;

namespace HolidayHub.Application.Tests;

public class HolidayServiceQueryTests
{
    [Fact]
    public async Task GetByIdAsyncReturnsRepositoryResultAndPropagatesCancellationToken()
    {
        var repository = new FakeHolidayRepository();
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        var result = await service.GetByIdAsync(404, cancellationSource.Token);

        Assert.Null(result);
        Assert.Equal(404, repository.RequestedId);
        Assert.Equal(cancellationSource.Token, repository.LastCancellationToken);
    }

    [Fact]
    public async Task GetPagedAsyncReturnsRepositoryResultWithoutTransformingQueryOrPagination()
    {
        var query = new HolidayQuery(2, 5, "Natal", new DateOnly(2026, 12, 25));
        var expected = new PagedResult<Holiday>(
            [new Holiday("Natal", new DateOnly(2026, 12, 25))],
            12,
            query.Page,
            query.PageSize);
        var repository = new FakeHolidayRepository(expected);
        var service = new HolidayService(repository);
        using var cancellationSource = new CancellationTokenSource();

        var result = await service.GetPagedAsync(query, cancellationSource.Token);

        Assert.Same(expected, result);
        Assert.Same(query, repository.ReceivedQuery);
        Assert.Equal(cancellationSource.Token, repository.LastCancellationToken);
    }

    private sealed class FakeHolidayRepository(PagedResult<Holiday>? pagedResult = null) : IHolidayRepository
    {
        public int? RequestedId { get; private set; }

        public HolidayQuery? ReceivedQuery { get; private set; }

        public CancellationToken LastCancellationToken { get; private set; }

        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct)
        {
            RequestedId = id;
            LastCancellationToken = ct;
            return Task.FromResult<Holiday?>(null);
        }

        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct)
        {
            ReceivedQuery = query;
            LastCancellationToken = ct;
            return Task.FromResult(pagedResult!);
        }

        public Task<Holiday?> GetByNaturalKeyAsync(DateOnly date, string name, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task AddAsync(Holiday holiday, CancellationToken ct) => throw new NotSupportedException();

        public Task UpdateAsync(Holiday holiday, CancellationToken ct) => throw new NotSupportedException();

        public Task DeleteAsync(Holiday holiday, CancellationToken ct) => throw new NotSupportedException();
    }
}
