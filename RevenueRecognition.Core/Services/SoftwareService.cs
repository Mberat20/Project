using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Products;
using RevenueRecognition.Core.Models.Products;

namespace RevenueRecognition.Core.Services;

public class SoftwareService
{
    private readonly AppDbContext _context;

    public SoftwareService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Software> AddSoftwareAsync(CreateSoftwareDto dto)
    {
        var software = new Software
        {
            Name = dto.Name,
            Description = dto.Description,
            CurrentVersion = dto.CurrentVersion,
            Category = dto.Category,
            YearlyLicensePrice = dto.YearlyLicensePrice
        };

        _context.Software.Add(software);
        await _context.SaveChangesAsync();
        return software;
    }

    public async Task<Discount> AddDiscountAsync(CreateDiscountDto dto)
    {
        var software = await _context.Software.FindAsync(dto.SoftwareId);
        if (software == null)
            throw new Exception("Software not found");

        var discount = new Discount
        {
            SoftwareId = dto.SoftwareId,
            Name = dto.Name,
            Target = dto.Target,
            Value = dto.Value,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        _context.Discounts.Add(discount);
        await _context.SaveChangesAsync();
        return discount;
    }

    public async Task<List<Software>> GetAllAsync()
    {
        return await _context.Software.ToListAsync();
    }
}