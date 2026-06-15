using RevenueRecognition.Core.Models.Customers;
using RevenueRecognition.Core.Models.Products;

namespace RevenueRecognition.Core.Models.Contracts;

public class Contract
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;

    public string SoftwareVersion { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int SupportYears { get; set; }

    public decimal Price { get; set; }

    public bool IsSigned { get; set; } = false;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}