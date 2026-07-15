using System.Net;
using System.Text;
using HolidayHub.Application.Abstractions;
using HolidayHub.Infrastructure.ExternalApi;
using Microsoft.Extensions.DependencyInjection;

namespace HolidayHub.Infrastructure.Tests;

public class ExternalHolidayApiResilienceTests
{
    [Fact]
    public void OptionsExposeDocumentedDefaults()
    {
        var options = new ExternalApiOptions();

        Assert.Equal(10, options.TimeoutSeconds);
        Assert.Equal(3, options.MaxRetryAttempts);
        Assert.Equal(2, options.RetryBackoffSeconds);
    }

    [Fact]
    public async Task TransientFailureIsRetriedBeforeSuccess()
    {
        var handler = new SequenceHandler(
            _ => Response(HttpStatusCode.InternalServerError),
            _ => Response(HttpStatusCode.OK, ValidPayload));
        var client = CreateClient(handler, FastOptions(maxRetryAttempts: 2));

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        Assert.Single(holidays);
        Assert.Equal(2, handler.CallCount);
    }

    [Fact]
    public async Task RetryExhaustionThrowsSpecificSyncException()
    {
        var handler = new SequenceHandler(_ => Response(HttpStatusCode.InternalServerError));
        var client = CreateClient(handler, FastOptions(maxRetryAttempts: 2));

        await Assert.ThrowsAsync<ExternalHolidaySyncException>(
            () => client.GetResolvedHolidaysAsync(2026, default));
        Assert.Equal(3, handler.CallCount);
    }

    [Fact]
    public async Task TimeoutIsRetriedUntilAttemptsAreExhausted()
    {
        var handler = new SequenceHandler(async ct =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Response(HttpStatusCode.OK, ValidPayload);
        });
        var client = CreateClient(handler, new ExternalApiOptions
        {
            TimeoutSeconds = 1,
            MaxRetryAttempts = 2,
            RetryBackoffSeconds = 0
        });

        await Assert.ThrowsAsync<ExternalHolidaySyncException>(
            () => client.GetResolvedHolidaysAsync(2026, default));
        Assert.Equal(3, handler.CallCount);
    }

    [Fact]
    public async Task InvalidPayloadThrowsSpecificSyncExceptionWithoutRetry()
    {
        var handler = new SequenceHandler(_ => Response(HttpStatusCode.OK, "not a json array"));
        var client = CreateClient(handler, FastOptions(maxRetryAttempts: 2));

        await Assert.ThrowsAsync<ExternalHolidaySyncException>(
            () => client.GetResolvedHolidaysAsync(2026, default));
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task CallerCancellationIsPropagatedWithoutRetryOrWrapping()
    {
        var handler = new SequenceHandler(async ct =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return Response(HttpStatusCode.OK, ValidPayload);
        });
        var client = CreateClient(handler, new ExternalApiOptions
        {
            TimeoutSeconds = 10,
            MaxRetryAttempts = 2,
            RetryBackoffSeconds = 0
        });
        using var cancellationSource = new CancellationTokenSource(TimeSpan.FromMilliseconds(30));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetResolvedHolidaysAsync(2026, cancellationSource.Token));
        Assert.Equal(1, handler.CallCount);
    }

    private static IExternalHolidayApiClient CreateClient(
        HttpMessageHandler handler,
        ExternalApiOptions options)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services
            .AddExternalHolidayApi(options)
            .ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider().GetRequiredService<IExternalHolidayApiClient>();
    }

    private static ExternalApiOptions FastOptions(int maxRetryAttempts) => new()
    {
        TimeoutSeconds = 1,
        MaxRetryAttempts = maxRetryAttempts,
        RetryBackoffSeconds = 0
    };

    private static HttpResponseMessage Response(HttpStatusCode status, string content = "") =>
        new(status)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };

    private const string ValidPayload = """
        [{"date":"25/12","title":"Natal","description":"","legislation":"","type":"feriado","startTime":"","endTime":"","variableDates":{}}]
        """;

    private sealed class SequenceHandler(params Func<CancellationToken, Task<HttpResponseMessage>>[] responses)
        : HttpMessageHandler
    {
        private int _callCount;

        public SequenceHandler(params Func<CancellationToken, HttpResponseMessage>[] responses)
            : this(responses.Select<Func<CancellationToken, HttpResponseMessage>, Func<CancellationToken, Task<HttpResponseMessage>>>(
                response => ct => Task.FromResult(response(ct))).ToArray())
        {
        }

        public int CallCount => _callCount;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var call = Interlocked.Increment(ref _callCount);
            var response = responses[Math.Min(call - 1, responses.Length - 1)];
            return response(cancellationToken);
        }
    }
}
