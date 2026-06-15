namespace RevenueRecognition.Core.DTOs.Contracts;

public class CreateContractDto
{
    public int CustomerId { get; set; }
    public int SoftwareId { get; set; }
    public string SoftwareVersion { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int SupportYears { get; set; }
}