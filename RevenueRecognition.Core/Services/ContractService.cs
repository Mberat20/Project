using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Contracts;
using RevenueRecognition.Core.Models.Contracts;
using RevenueRecognition.Core.Models.Products;

namespace RevenueRecognition.Core.Services;

public class ContractService
{
    private readonly AppDbContext _context;

    public ContractService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Contract> CreateContractAsync(CreateContractDto dto)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == dto.CustomerId && !c.IsDeleted);
        if (customer == null)
            throw new Exception("Customer not found");

        var software = await _context.Software
            .Include(s => s.Discounts)
            .FirstOrDefaultAsync(s => s.Id == dto.SoftwareId);
        if (software == null)
            throw new Exception("Software not found");

        var duration = (dto.EndDate - dto.StartDate).Days;
        if (duration < 3 || duration > 30)
            throw new Exception("Contract duration must be between 3 and 30 days");

        if (dto.SupportYears < 0 || dto.SupportYears > 3)
            throw new Exception("Support years must be between 0 and 3");

        var alreadyHasActive = await _context.Contracts
            .AnyAsync(c => c.CustomerId == dto.CustomerId
                        && c.SoftwareId == dto.SoftwareId
                        && !c.IsSigned
                        && c.EndDate >= DateTime.Now);
        if (alreadyHasActive)
            throw new Exception("Customer already has an active contract for this product");

        decimal basePrice = software.YearlyLicensePrice + dto.SupportYears * 1000m;

        decimal bestDiscount = software.Discounts
            .Where(d => d.Target == DiscountTarget.Purchase
                     && d.StartDate <= dto.StartDate
                     && d.EndDate >= dto.StartDate)
            .Select(d => d.Value)
            .DefaultIfEmpty(0)
            .Max();

        bool isReturning = await IsReturningCustomerAsync(dto.CustomerId);
        decimal returningDiscount = isReturning ? 5m : 0m;

        decimal totalDiscountPercent = bestDiscount + returningDiscount;
        decimal finalPrice = basePrice * (1 - totalDiscountPercent / 100m);

        var contract = new Contract
        {
            CustomerId = dto.CustomerId,
            SoftwareId = dto.SoftwareId,
            SoftwareVersion = dto.SoftwareVersion,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            SupportYears = dto.SupportYears,
            Price = finalPrice,
            IsSigned = false
        };

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
        return contract;
    }

    private async Task<bool> IsReturningCustomerAsync(int customerId)
    {
        bool hasSignedContract = await _context.Contracts
            .AnyAsync(c => c.CustomerId == customerId && c.IsSigned);
        return hasSignedContract;
    }
}