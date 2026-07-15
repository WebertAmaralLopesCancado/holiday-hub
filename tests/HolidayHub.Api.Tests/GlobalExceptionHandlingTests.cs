using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;
using HolidayHub.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace HolidayHub.Api.Tests;

public class GlobalExceptionHandlingTests
{
    [Fact]
    public async Task UnexpectedExceptionReturnsGenericProblemDetailsAndLogsError()
    {
        var logs = new RecordingLoggerProvider();
        using var factory = new HolidayHubWebApplicationFactory().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IHolidayService>();
                services.AddScoped<IHolidayService, ThrowingHolidayService>();
                services.AddLogging(logging => logging.AddProvider(logs));
            }));
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "Unexpected", date = "2026-01-01" });
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(500, body.GetProperty("status").GetInt32());
        Assert.Equal("Internal Server Error", body.GetProperty("title").GetString());
        Assert.True(body.TryGetProperty("type", out _));
        Assert.True(body.TryGetProperty("instance", out _));
        Assert.True(body.TryGetProperty("traceId", out _));
        Assert.DoesNotContain(ThrowingHolidayService.Secret, body.ToString(), StringComparison.Ordinal);
        Assert.Contains(logs.Entries, entry => entry.Level == LogLevel.Error && entry.Exception is InvalidOperationException);
    }

    [Fact]
    public async Task ExpectedValidationNotFoundAndConflictReturnProblemDetails()
    {
        var logs = new RecordingLoggerProvider();
        using var factory = new HolidayHubWebApplicationFactory().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
                services.AddLogging(logging => logging.AddProvider(logs))));
        using var client = factory.CreateClient();

        var validation = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "", date = "2026-01-01" });
        var validationBody = await validation.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(HttpStatusCode.BadRequest, validation.StatusCode);
        Assert.Equal("application/problem+json", validation.Content.Headers.ContentType?.MediaType);
        Assert.True(validationBody.GetProperty("errors").TryGetProperty("name", out _));

        var notFound = await client.PutAsJsonAsync(
            "/api/holidays/2147483647",
            new { name = "Missing", date = "2026-01-01" });
        var notFoundBody = await notFound.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        Assert.Equal(404, notFoundBody.GetProperty("status").GetInt32());

        var request = new { name = "Duplicate", date = "2026-02-01" };
        await client.PostAsJsonAsync("/api/holidays", request);
        var conflict = await client.PostAsJsonAsync("/api/holidays", request);
        var conflictBody = await conflict.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        Assert.Equal(409, conflictBody.GetProperty("status").GetInt32());
        Assert.DoesNotContain(logs.Entries, entry => entry.Level == LogLevel.Error);
    }

    [Fact]
    public async Task UpdateNaturalKeyCollisionIsObservedAsUnhandledProblemDetails()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var first = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "Shared key", date = "2026-03-01" });
        var second = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "Other key", date = "2026-03-02" });
        var secondBody = await second.Content.ReadFromJsonAsync<JsonElement>();
        var secondId = secondBody.GetProperty("id").GetInt32();

        var collision = await client.PutAsJsonAsync(
            $"/api/holidays/{secondId}",
            new { name = "Shared key", date = "2026-03-01" });
        var collisionBody = await collision.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.InternalServerError, collision.StatusCode);
        Assert.Equal("application/problem+json", collision.Content.Headers.ContentType?.MediaType);
        Assert.Equal(500, collisionBody.GetProperty("status").GetInt32());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    }

    private sealed class ThrowingHolidayService : IHolidayService
    {
        public const string Secret = "sensitive-stack-detail";
        public Task<Holiday> CreateAsync(string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct) =>
            throw new InvalidOperationException(Secret);
        public Task<Holiday?> GetByIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();
        public Task<PagedResult<Holiday>> GetPagedAsync(HolidayQuery query, CancellationToken ct) => throw new NotSupportedException();
        public Task<Holiday> UpdateAsync(int id, string name, DateOnly date, string? description, string? legislation, string? type, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(int id, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        private readonly ConcurrentQueue<LogEntry> _entries = new();
        public IReadOnlyCollection<LogEntry> Entries => _entries.ToArray();
        public ILogger CreateLogger(string categoryName) => new RecordingLogger(_entries);
        public void Dispose() { }

        private sealed class RecordingLogger(ConcurrentQueue<LogEntry> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                entries.Enqueue(new LogEntry(logLevel, exception));
        }
    }

    private sealed record LogEntry(LogLevel Level, Exception? Exception);
}
