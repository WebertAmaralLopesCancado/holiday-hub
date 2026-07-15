using HolidayHub.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Polly;

namespace HolidayHub.Infrastructure.ExternalApi;

public static class ExternalHolidayApiRegistration
{
    public static IHttpClientBuilder AddExternalHolidayApi(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services.AddExternalHolidayApi(ExternalApiOptions.FromConfiguration(configuration));

    public static IHttpClientBuilder AddExternalHolidayApi(
        this IServiceCollection services,
        ExternalApiOptions options)
    {
        services.AddSingleton(options);
        services.AddSingleton<HolidayDateResolver>();
        services.AddTransient<IExternalHolidayApiClient, ExternalHolidayApiClient>();

        var clientBuilder = services
            .AddHttpClient<ExternalHolidayRawClient>(client =>
            {
                client.BaseAddress = new Uri(options.BaseUrl);
            });

        clientBuilder.AddResilienceHandler("ExternalHolidayApi", (pipeline, context) =>
            {
                var logger = context.ServiceProvider.GetRequiredService<ILogger<ExternalHolidayRawClient>>();
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.MaxRetryAttempts,
                    Delay = TimeSpan.FromSeconds(options.RetryBackoffSeconds),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = false,
                    OnRetry = arguments =>
                    {
                        logger.LogWarning(
                            arguments.Outcome.Exception,
                            "External holiday API transient failure. Retry attempt {RetryAttempt}.",
                            arguments.AttemptNumber + 1);
                        return default;
                    }
                });
                pipeline.AddTimeout(TimeSpan.FromSeconds(options.TimeoutSeconds));
            });

        return clientBuilder;
    }
}
