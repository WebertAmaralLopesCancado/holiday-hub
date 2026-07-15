using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using HolidayHub.Application.Services;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using HolidayHub.Worker;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HolidayHub.Infrastructure.Tests;

public class HolidaySyncWorkerTests
{
    [Fact]
    public async Task WorkerExecutesImmediatelyAndUsesYearFromTimeProvider()
    {
        await using var fixture = await WorkerFixture.CreateAsync(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero));

        await fixture.Worker.StartAsync(default);
        await fixture.Client.WaitForCallsAsync(1);

        Assert.Equal([2026], fixture.Client.Years);
        await fixture.Worker.StopAsync(default);
    }

    [Fact]
    public async Task WorkerExecutesNextCycleAfterConfiguredIntervalWithNewYear()
    {
        await using var fixture = await WorkerFixture.CreateAsync(new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero));
        await fixture.Worker.StartAsync(default);
        await fixture.Client.WaitForCallsAsync(1);

        fixture.TimeProvider.Advance(TimeSpan.FromHours(1), new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));
        await fixture.Client.WaitForCallsAsync(2);

        Assert.Equal([2026, 2027], fixture.Client.Years);
        await fixture.Worker.StopAsync(default);
    }

    [Fact]
    public async Task WorkerShutdownCancelsSynchronizationCooperatively()
    {
        await using var fixture = await WorkerFixture.CreateAsync(
            new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero),
            blockClient: true);
        await fixture.Worker.StartAsync(default);
        await fixture.Client.WaitForCallsAsync(1);

        await fixture.Worker.StopAsync(default);

        Assert.True(fixture.Client.LastCancellationToken.IsCancellationRequested);
    }

    private sealed class WorkerFixture : IAsyncDisposable
    {
        private readonly ServiceProvider _services;
        private readonly SqliteConnection _connection;

        private WorkerFixture(
            ServiceProvider services,
            SqliteConnection connection,
            ManualTimeProvider timeProvider,
            RecordingExternalClient client)
        {
            _services = services;
            _connection = connection;
            TimeProvider = timeProvider;
            Client = client;
            Worker = services.GetRequiredService<HolidaySyncWorker>();
        }

        public HolidaySyncWorker Worker { get; }

        public ManualTimeProvider TimeProvider { get; }

        public RecordingExternalClient Client { get; }

        public static async Task<WorkerFixture> CreateAsync(DateTimeOffset now, bool blockClient = false)
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var timeProvider = new ManualTimeProvider(now);
            var client = new RecordingExternalClient(blockClient);
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton(connection);
            services.AddSingleton<TimeProvider>(timeProvider);
            services.AddSingleton(client);
            services.AddSingleton<IExternalHolidayApiClient>(client);
            services.AddSingleton(new WorkerOptions { SyncIntervalHours = 1 });
            services.AddDbContext<HolidayHubDbContext>(options => options.UseSqlite(connection));
            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<IHolidaySynchronizationService, HolidaySynchronizationService>();
            services.AddScoped<SynchronizationTransaction>();
            services.AddSingleton<HolidaySyncWorker>();
            var provider = services.BuildServiceProvider();

            await using (var scope = provider.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>().Database.MigrateAsync();
            }

            return new WorkerFixture(provider, connection, timeProvider, client);
        }

        public async ValueTask DisposeAsync()
        {
            await Worker.StopAsync(default);
            await _services.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }

    private sealed class RecordingExternalClient(bool block) : IExternalHolidayApiClient
    {
        private readonly SemaphoreSlim _calls = new(0);

        public List<int> Years { get; } = [];

        public CancellationToken LastCancellationToken { get; private set; }

        public async Task<IReadOnlyList<ResolvedHoliday>> GetResolvedHolidaysAsync(int syncYear, CancellationToken ct)
        {
            Years.Add(syncYear);
            LastCancellationToken = ct;
            _calls.Release();

            if (block)
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            }

            return [];
        }

        public async Task WaitForCallsAsync(int count)
        {
            while (Years.Count < count)
            {
                await _calls.WaitAsync(TimeSpan.FromSeconds(5));
            }
        }
    }

    private sealed class ManualTimeProvider(DateTimeOffset now) : TimeProvider
    {
        private readonly List<ManualTimer> _timers = [];
        private DateTimeOffset _now = now;

        public override DateTimeOffset GetUtcNow() => _now;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = new ManualTimer(callback, state, dueTime, period);
            _timers.Add(timer);
            return timer;
        }

        public void Advance(TimeSpan elapsed, DateTimeOffset newNow)
        {
            _now = newNow;
            foreach (var timer in _timers.ToArray())
            {
                timer.Advance(elapsed);
            }
        }

        private sealed class ManualTimer(
            TimerCallback callback,
            object? state,
            TimeSpan dueTime,
            TimeSpan period) : ITimer
        {
            private TimeSpan _remaining = dueTime;
            private bool _disposed;

            public bool Change(TimeSpan dueTime, TimeSpan period) => true;

            public void Advance(TimeSpan elapsed)
            {
                if (_disposed || elapsed < _remaining)
                {
                    _remaining -= elapsed;
                    return;
                }

                callback(state);
                _remaining = period;
            }

            public void Dispose() => _disposed = true;

            public ValueTask DisposeAsync()
            {
                Dispose();
                return ValueTask.CompletedTask;
            }
        }
    }
}
