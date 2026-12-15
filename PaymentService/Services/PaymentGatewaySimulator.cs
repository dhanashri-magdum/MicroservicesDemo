using Microsoft.Extensions.Logging;

namespace PaymentService.Services;

public class PaymentGatewaySimulator
{
    private readonly ILogger<PaymentGatewaySimulator> _logger;

    public PaymentGatewaySimulator(
        ILogger<PaymentGatewaySimulator> logger)
    {
        _logger = logger;
    }

    public async Task ProcessPaymentAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Calling Payment Gateway for Order {OrderId}",
            orderId);

        await Task.Delay(1000, cancellationToken);

        // Simulate payment gateway failure
        throw new HttpRequestException(
            "Payment Gateway temporarily unavailable");
    }
}