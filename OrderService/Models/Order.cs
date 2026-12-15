using Microsoft.EntityFrameworkCore;

namespace OrderService.Models;

public class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = "";

    [Precision(18, 2)]
    public decimal Amount { get; set; }

    public DateTime CreatedOn { get; set; }
}