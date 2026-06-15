namespace RevenueRecognition.Core.Models.Customers;

public class CompanyCustomer : Customer
{
    public string CompanyName { get; set; } = null!;
    public string Krs { get; set; } = null!;
}