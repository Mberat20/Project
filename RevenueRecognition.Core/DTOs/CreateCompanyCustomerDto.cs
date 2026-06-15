namespace RevenueRecognition.Core.DTOs.Customers;

public class CreateCompanyCustomerDto
{
    public string CompanyName { get; set; } = null!;
    public string Krs { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
}