using OrderService.Models;

namespace OrderService.Services;

public interface IMessagePublisher
{
    Task PublishAsync(OrderCreatedEvent orderEvent);
}