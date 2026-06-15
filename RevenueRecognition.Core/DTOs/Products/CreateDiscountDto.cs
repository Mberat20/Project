using RevenueRecognition.Core.Models.Products;

namespace RevenueRecognition.Core.DTOs.Products;

public class CreateDiscountDto
{
    public int SoftwareId { get; set; }
    public string Name { get; set; } = null!;
    public DiscountTarget Target { get; set; }
    public decimal Value { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}