using System.Collections.Concurrent;
using System.Net;
using System.Text;
using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Models;
using HolidayHub.Application.Services;
using HolidayHub.Infrastructure.ExternalApi;
using HolidayHub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HolidayHub.Infrastructure.Tests;

public class WorkerStructuredLoggingTests
{
    [Fact]
    public async Task SuccessfulCycleLogsStartAndStructuredResultCounts()
    {
        await using var fixture = await WorkerLoggingFixture.CreateAsync(
            new SynchronizationResult(1, 1, 1, 1));

        await fixture.Worker.StartAsync(default);
        await fixture.Service.WaitForCallAsync();
        var completion = await fixture.Logs.WaitForAsync(
            entry => entry.Category == typeof(HolidayHub.Worker.HolidaySyncWorker).FullName &&
                     entry.Level == LogLevel.Information &&
                     entry.HasProperty("InsertedCount", 1));

        Assert.Contains(fixture.Logs.Entries, entry =>
            entry.Level == LogLevel.Information && entry.HasProperty("SyncYear", DateTime.UtcNow.Year));
        Assert.True(completion.HasProperty("UpdatedCount", 1));
        Assert.True(completion.HasProperty("ProtectedCount", 1));
        Assert.True(completion.HasProperty("UnresolvedCount", 1));
    }

    [Fact]
    public async Task TransientRetriesLogWarningWithAttemptNumber()
    {
        var logs = new RecordingLoggerProvider();
        var handler = new SequenceHandler(
            HttpStatusCode.InternalServerError,
            HttpStatusCode.InternalServerError,
            HttpStatusCode.OK);
        using var services = CreateExternalClientServices(logs, handler);

        await services.GetRequiredService<IExternalHolidayApiClient>()
            .GetResolvedHolidaysAsync(2026, default);

        var retries = logs.Entries
            .Where(entry => entry.Category == typeof(ExternalHolidayRawClient).FullName &&
                            entry.Level == LogLevel.Warning &&
                            entry.Properties.ContainsKey("RetryAttempt"))
            .ToArray();
        Assert.Equal(2, retries.Length);
        Assert.Equal([1, 2], retries.Select(entry => entry.Properties["RetryAttempt"]));
    }

    [Fact]
    public async Task DefinitiveSynchronizationFailureLogsErrorWithException()
    {
        var failure = new ExternalHolidaySyncException(
            "External API retries exhausted.",
            new HttpRequestException("HTTP 500"));
        await using var fixture = await WorkerLoggingFixture.CreateAsync(exception: failure);

        await fixture.Worker.StartAsync(default);
        await fixture.Service.WaitForCallAsync();
        var entry = await fixture.Logs.WaitForAsync(log =>
            log.Category == typeof(HolidayHub.Worker.HolidaySyncWorker).FullName &&
            log.Level == LogLevel.Error);

        Assert.Same(failure, entry.Exception);
    }

    [Fact]
    public async Task UnresolvedHolidayLogsWarningWithTitleYearAndReason()
    {
        var logs = new RecordingLoggerProvider();
        var handler = new SequenceHandler(HttpStatusCode.OK, payload: """
            [{"date":"","title":"Sexta-Feira da Paixão","description":"","legislation":"","type":"feriado","startTime":"","endTime":"","variableDates":{}}]
            """);
        using var services = CreateExternalClientServices(logs, handler);

        var holidays = await services.GetRequiredService<IExternalHolidayApiClient>()
            .GetResolvedHolidaysAsync(2026, default);

        Assert.Empty(holidays);
        var warning = Assert.Single(logs.Entries.Where(entry =>
            entry.Category == typeof(ExternalHolidayApiClient).FullName &&
            entry.Level == LogLevel.Warning));
        Assert.True(warning.HasProperty("HolidayTitle", "Sexta-Feira da Paixão"));
        Assert.True(warning.HasProperty("SyncYear", 2026));
        Assert.True(warning.Properties.ContainsKey("Reason"));
    }

    private static ServiceProvider CreateExternalClientServices(
        RecordingLoggerProvider logs,
        HttpMessageHandler handler)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddProvider(logs));
        services.AddExternalHolidayApi(new ExternalApiOptions
        {
            TimeoutSeconds = 1,
            MaxRetryAttempts = 2,
            RetryBackoffSeconds = 0
        }).ConfigurePrimaryHttpMessageHandler(() => handler);
        return services.BuildServiceProvider();
    }

    private sealed class WorkerLoggingFixture : IAsyncDisposable
    {
        private readonly ServiceProvider _services;
        private readonly SqliteConnection _connection;

        private WorkerLoggingFixture(
            ServiceProvider services,
            SqliteConnection connection,
            RecordingSynchronizationService service,
            RecordingLoggerProvider logs)
        {
            _services = services;
            _connection = connection;
            Service = service;
            Logs = logs;
            Worker = services.GetRequiredService<HolidayHub.Worker.HolidaySyncWorker>();
        }

        public HolidayHub.Worker.HolidaySyncWorker Worker { get; }
        public RecordingSynchronizationService Service { get; }
        public RecordingLoggerProvider Logs { get; }

        public static async Task<WorkerLoggingFixture> CreateAsync(
            SynchronizationResult? result = null,
            Exception? exception = null)
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var logs = new RecordingLoggerProvider();
            var service = new RecordingSynchronizationService(
                result ?? new SynchronizationResult(0, 0, 0, 0),
                exception);
            var registrations = new ServiceCollection();
            registrations.AddLogging(builder => builder.AddProvider(logs));
            registrations.AddSingleton(connection);
            registrations.AddSingleton<TimeProvider>(TimeProvider.System);
            registrations.AddSingleton(new HolidayHub.Worker.WorkerOptions { SyncIntervalHours = 24 });
            registrations.AddDbContext<HolidayHubDbContext>(options => options.UseSqlite(connection));
            registrations.AddSingleton(service);
            registrations.AddScoped<IHolidaySynchronizationService>(_ => service);
            registrations.AddScoped<SynchronizationTransaction>();
            registrations.AddSingleton<HolidayHub.Worker.HolidaySyncWorker>();
            var services = registrations.BuildServiceProvider();

            await using (var scope = services.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>()
                    .Database.MigrateAsync();
            }

            return new WorkerLoggingFixture(services, connection, service, logs);
        }

        public async ValueTask DisposeAsync()
        {
            await Worker.StopAsync(default);
            await _services.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }

    private sealed class RecordingSynchronizationService(
        SynchronizationResult result,
        Exception? exception) : IHolidaySynchronizationService
    {
        private readonly TaskCompletionSource _called = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<SynchronizationResult> SynchronizeAsync(int syncYear, CancellationToken ct)
        {
            _called.TrySetResult();
            return exception is null
                ? Task.FromResult(result)
                : Task.FromException<SynchronizationResult>(exception);
        }

        public Task WaitForCallAsync() => _called.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class SequenceHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode[] _statuses;
        private readonly string _payload;
        private int _calls;

        public SequenceHandler(params HttpStatusCode[] statuses) : this(statuses, ValidPayload) { }

        public SequenceHandler(HttpStatusCode status, string payload) : this([status], payload) { }

        private SequenceHandler(HttpStatusCode[] statuses, string payload)
        {
            _statuses = statuses;
            _payload = payload;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var call = Interlocked.Increment(ref _calls);
            var status = _statuses[Math.Min(call - 1, _statuses.Length - 1)];
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(status == HttpStatusCode.OK ? _payload : "", Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        private readonly ConcurrentQueue<LogEntry> _entries = new();
        public IReadOnlyCollection<LogEntry> Entries => _entries.ToArray();

        public ILogger CreateLogger(string categoryName) => new RecordingLogger(categoryName, _entries);
        public void Dispose() { }

        public async Task<LogEntry> WaitForAsync(Func<LogEntry, bool> predicate)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            while (!timeout.IsCancellationRequested)
            {
                var entry = _entries.FirstOrDefault(predicate);
                if (entry is not null)
                {
                    return entry;
                }

                await Task.Delay(10, timeout.Token);
            }

            throw new TimeoutException("Expected log entry was not emitted.");
        }

        private sealed class RecordingLogger(
            string category,
            ConcurrentQueue<LogEntry> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(
                LogLevel logLevel,
                EventId eventId,
                TState state,
                Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                var properties = state is IEnumerable<KeyValuePair<string, object?>> values
                    ? values.ToDictionary(pair => pair.Key, pair => pair.Value)
                    : new Dictionary<string, object?>();
                entries.Enqueue(new LogEntry(category, logLevel, exception, properties));
            }
        }
    }

    private sealed record LogEntry(
        string Category,
        LogLevel Level,
        Exception? Exception,
        IReadOnlyDictionary<string, object?> Properties)
    {
        public bool HasProperty(string name, object expected) =>
            Properties.TryGetValue(name, out var actual) && Equals(actual, expected);
    }

    private const string ValidPayload = """
        [{"date":"25/12","title":"Natal","description":"","legislation":"","type":"feriado","startTime":"","endTime":"","variableDates":{}}]
        """;
}
