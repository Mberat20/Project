namespace RevenueRecognition.Core.DTOs.Contracts;

public class CreatePaymentDto
{
    public int ContractId { get; set; }
    public decimal Amount { get; set; }
}