using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMessagePublisher _publisher;

    public OrdersController(
        AppDbContext db,
        IMessagePublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] Order order)
    {
        order.CreatedOn = DateTime.UtcNow;

        _db.Orders.Add(order);

        await _db.SaveChangesAsync();

        var orderEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CustomerName = order.CustomerName,
            Amount = order.Amount
        };

        await _publisher.PublishAsync(orderEvent);

        return Ok(orderEvent);
    }
}