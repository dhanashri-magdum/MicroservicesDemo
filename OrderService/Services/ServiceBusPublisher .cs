using OrderService.Models;

namespace OrderService.Services;

public class ServiceBusPublisher : IMessagePublisher
{
    public Task PublishAsync(
        OrderCreatedEvent orderEvent)
    {
        return Task.CompletedTask;
    }
}