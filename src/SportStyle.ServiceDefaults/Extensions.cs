using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Microsoft.Extensions.Http.Resilience; // Потрібно для HttpRetryStrategyOptions
using Polly; // Потрібно для DelayBackoffType

namespace Microsoft.Extensions.Hosting;

public static class Extensions
{
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.ConfigureOpenTelemetry();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Вмикаємо Service Discovery (як ми робили в Лаб 5)
            http.AddServiceDiscovery();

            // --- ВИМОГА: Custom Resilience ---
            http.AddResilienceHandler("custom-pipeline", static builder =>
            {
                // 1. Custom Retry Policy (Політика повторів)
                builder.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = TimeSpan.FromSeconds(2),
                    BackoffType = DelayBackoffType.Exponential
                });

                // 2. Custom Circuit Breaker (Патерн Запобіжник)
                // Якщо 50% запитів падають протягом 10 секунд, ми "розмикаємо коло" на 5 секунд
                builder.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    SamplingDuration = TimeSpan.FromSeconds(10),
                    FailureRatio = 0.5,
                    MinimumThroughput = 5,
                    BreakDuration = TimeSpan.FromSeconds(5)
                });

                // 3. Timeout (Загальний таймаут на запит)
                builder.AddTimeout(TimeSpan.FromSeconds(30));
            });
        });

        builder.Services.AddHealthChecks()
            .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

  //lab 5: Structured Logging (Структуроване логування)

  // метод ConfigureOpenTelemetry.
  // Дашборд: Вкладка Console Logs або Structured Logs.
    public static IHostApplicationBuilder ConfigureOpenTelemetry(this IHostApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            });

        builder.Services.AddOpenTelemetryExporters();

        return builder;
    }

    private static IServiceCollection AddOpenTelemetryExporters(this IServiceCollection services)
    {
        var useOtlpExporter = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT"));

        if (useOtlpExporter)
        {
            services.AddOpenTelemetry().UseOtlpExporter();
        }

        return services;
    }

    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        // /health для перевірки готовності
        app.MapHealthChecks("/health");

        // /alive для перевірки "живучості" (liveness probe)
        app.MapHealthChecks("/alive", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("live")
        });

        return app;
    }
}