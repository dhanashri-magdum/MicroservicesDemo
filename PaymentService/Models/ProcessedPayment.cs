namespace PaymentService.Models;

public class ProcessedPayment
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string MessageId { get; set; }
        = string.Empty;

    public string Status { get; set; }
        = "Completed";

    public DateTime ProcessedOn { get; set; }
}