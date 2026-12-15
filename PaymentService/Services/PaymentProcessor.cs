using Microsoft.EntityFrameworkCore;
using OrderService.Models;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Services;

public class PaymentProcessor
{
    private readonly PaymentDbContext _db;

    private readonly PaymentGatewayResilience _resilience;

    public PaymentProcessor(
        PaymentDbContext db,
        PaymentGatewayResilience resilience)
    {
        _db = db;
        _resilience = resilience;
    }

    public async Task<bool> ProcessAsync(
        OrderCreatedEvent order,
        string messageId,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                cancellationToken);

        var alreadyProcessed =
            await _db.ProcessedPayments.AnyAsync(
                x => x.OrderId == order.OrderId,
                cancellationToken);

        if (alreadyProcessed)
        {
            return false;
        }

        await _resilience.ProcessAsync(
       order.OrderId,
       cancellationToken);

        _db.ProcessedPayments.Add(
            new ProcessedPayment
            {
                OrderId = order.OrderId,
                MessageId = messageId,
                Status = "Completed",
                ProcessedOn = DateTime.UtcNow
            });

        await _db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}