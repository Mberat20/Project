namespace RevenueRecognition.Core.Models.Products;

public enum DiscountTarget
{
    Purchase,
    Subscription
}

public class Discount
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public DiscountTarget Target { get; set; }
    public decimal Value { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int SoftwareId { get; set; }
    public Software Software { get; set; } = null!;
}