using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderService.Models;
using PaymentService.Services;
using System.Text.Json;
public class PaymentWorker : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<PaymentWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public PaymentWorker(
        ServiceBusClient client,
        IServiceScopeFactory scopeFactory,
        ILogger<PaymentWorker> logger)
    {
        _client = client;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await using var processor =
            _client.CreateProcessor(
                "orders-topic",
                "payment-subscription",
                new ServiceBusProcessorOptions
                {
                    AutoCompleteMessages = false,
                    MaxConcurrentCalls = 1,
                    MaxAutoLockRenewalDuration =
                        TimeSpan.FromMinutes(5)
                });

        processor.ProcessMessageAsync += ProcessMessageAsync;
        processor.ProcessErrorAsync += ProcessErrorAsync;

        await processor.StartProcessingAsync(stoppingToken);

        _logger.LogInformation(
            "PaymentService started listening...");

        try
        {
            await Task.Delay(
                Timeout.InfiniteTimeSpan,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        finally
        {
            await processor.StopProcessingAsync(
                CancellationToken.None);
        }
    }

    private async Task ProcessMessageAsync(
    ProcessMessageEventArgs args)
    {
        var message = args.Message;
        _logger.LogInformation(
    "Received MessageId: {MessageId}, DeliveryCount: {DeliveryCount}",
    message.MessageId,
    message.DeliveryCount);

        try
        {
            var order =
                JsonSerializer.Deserialize<OrderCreatedEvent>(
                    message.Body.ToString(),
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (order == null || order.OrderId <= 0)
            {
                await args.DeadLetterMessageAsync(
                    message,
                    "InvalidOrder",
                    "Invalid order event");

                return;
            }

            using var scope = _scopeFactory.CreateScope();

            var paymentProcessor =
                scope.ServiceProvider.GetRequiredService<
                    PaymentProcessor>();

            var processed =
                await paymentProcessor.ProcessAsync(
                    order,
                    message.MessageId,
                    args.CancellationToken);
            // TEMPORARY: Simulate payment gateway failure
            throw new HttpRequestException(
                "Simulated payment gateway failure");

            if (processed)
            {
                _logger.LogInformation(
                    "Payment completed for Order {OrderId}",
                    order.OrderId);
            }
            else
            {
                _logger.LogInformation(
                    "Duplicate order {OrderId}. Skipping payment.",
                    order.OrderId);
            }

            await args.CompleteMessageAsync(message);
        }
        catch (Polly.CircuitBreaker.BrokenCircuitException ex)
        {
            _logger.LogWarning(
                ex,
                "Circuit breaker OPEN. Order message {MessageId}",
                message.MessageId);

            await args.AbandonMessageAsync(
                message,
                cancellationToken: args.CancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Payment gateway failed. Message {MessageId}, Delivery {DeliveryCount}",
                message.MessageId,
                message.DeliveryCount);

            await args.AbandonMessageAsync(
                message,
                cancellationToken: args.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected payment processing failure. Message {MessageId}",
                message.MessageId);

            await args.DeadLetterMessageAsync(
                message,
                "UnexpectedProcessingFailure",
                ex.GetType().Name,
                cancellationToken: args.CancellationToken);
        }
    }
    private Task ProcessErrorAsync(
        ProcessErrorEventArgs args)
    {
        _logger.LogError(
            args.Exception,
            "Service Bus processor error");

        return Task.CompletedTask;
    }

    private static async Task ProcessPaymentAsync(
        OrderCreatedEvent order)
    {
        await Task.Delay(1000);

        Console.WriteLine(
            $"Payment processed for Order {order.OrderId}");
    }
}