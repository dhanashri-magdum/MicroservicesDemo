using Microsoft.Extensions.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace PaymentService.Services;

public class PaymentGatewayResilience
{
    private readonly ResiliencePipeline _pipeline;

    private readonly PaymentGatewaySimulator _gateway;

    private readonly ILogger<PaymentGatewayResilience> _logger;

    public PaymentGatewayResilience(
        PaymentGatewaySimulator gateway,
        ILogger<PaymentGatewayResilience> logger)
    {
        _gateway = gateway;
        _logger = logger;

        _pipeline = new ResiliencePipelineBuilder()
            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>(),

                FailureRatio = 1.0,

                MinimumThroughput = 2,

                SamplingDuration =
                    TimeSpan.FromSeconds(30),

                BreakDuration =
                    TimeSpan.FromSeconds(20),

                OnOpened = args =>
                {
                    _logger.LogWarning(
                        "CIRCUIT BREAKER OPEN");

                    return ValueTask.CompletedTask;
                },

                OnClosed = args =>
                {
                    _logger.LogInformation(
                        "CIRCUIT BREAKER CLOSED");

                    return ValueTask.CompletedTask;
                },

                OnHalfOpened = args =>
                {
                    _logger.LogInformation(
                        "CIRCUIT BREAKER HALF-OPEN");

                    return ValueTask.CompletedTask;
                }
            })
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<HttpRequestException>(),

                MaxRetryAttempts = 2,

                Delay = TimeSpan.FromSeconds(2),

                BackoffType = DelayBackoffType.Exponential,

                UseJitter = true,

                OnRetry = args =>
                {
                    _logger.LogWarning(
                        "Retrying payment. Attempt {Attempt}",
                        args.AttemptNumber + 1);

                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    public async Task ProcessAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        await _pipeline.ExecuteAsync(
            async token =>
            {
                await _gateway.ProcessPaymentAsync(
                    orderId,
                    token);
            },
            cancellationToken);
    }
}