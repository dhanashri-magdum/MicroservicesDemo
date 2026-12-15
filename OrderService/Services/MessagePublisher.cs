using Azure.Messaging.ServiceBus;
using OrderService.Models;
using System.Text.Json;

namespace OrderService.Services;

public class MessagePublisher : IMessagePublisher
{
    private readonly ServiceBusSender _sender;

    public MessagePublisher(
        ServiceBusClient client,
        IConfiguration configuration)
    {
        var topicName =
            configuration["ServiceBus:TopicName"]
            ?? throw new InvalidOperationException(
                "Topic name missing");

        _sender = client.CreateSender(topicName);
    }

    public async Task PublishAsync(
        OrderCreatedEvent orderEvent)
    {
        var json =
            JsonSerializer.Serialize(orderEvent);

        var message = new ServiceBusMessage(json)
        {
            MessageId =
                $"OrderCreated-{orderEvent.OrderId}",

            Subject = "OrderCreated",

            ContentType = "application/json"
        };

        await _sender.SendMessageAsync(message);
    }
}