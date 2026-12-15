namespace OrderService.Models;

public class OrderCreatedEvent
{
    public int OrderId { get; set; }

    public string CustomerName { get; set; } = "";

    public decimal Amount { get; set; }
}