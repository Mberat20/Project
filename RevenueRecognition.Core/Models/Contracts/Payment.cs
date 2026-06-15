namespace RevenueRecognition.Core.Models.Contracts;

public class Payment
{
    public int Id { get; set; }

    public int ContractId { get; set; }
    public Contract Contract { get; set; } = null!;

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public bool IsRefunded { get; set; } = false;
}