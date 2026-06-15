using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Contracts;
using RevenueRecognition.Core.Models.Contracts;

namespace RevenueRecognition.Core.Services;

public class PaymentService
{
    private readonly AppDbContext _context;

    public PaymentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> PayAsync(CreatePaymentDto dto)
    {
        var contract = await _context.Contracts
            .Include(c => c.Payments)
            .FirstOrDefaultAsync(c => c.Id == dto.ContractId);
        if (contract == null)
            throw new Exception("Contract not found");

        if (contract.IsSigned)
            throw new Exception("Contract is already fully paid");

        var now = DateTime.Now;

        if (now > contract.EndDate)
        {
            foreach (var oldPayment in contract.Payments.Where(p => !p.IsRefunded))
                oldPayment.IsRefunded = true;

            await _context.SaveChangesAsync();
            throw new Exception("Payment date has passed. Previous payments were refunded. A new offer is required");
        }

        if (now < contract.StartDate)
            throw new Exception("Payment cannot be accepted before the contract start date");

        if (dto.Amount <= 0)
            throw new Exception("Payment amount must be positive");

        decimal alreadyPaid = contract.Payments
            .Where(p => !p.IsRefunded)
            .Sum(p => p.Amount);

        decimal remaining = contract.Price - alreadyPaid;

        if (dto.Amount > remaining)
            throw new Exception($"Payment exceeds the remaining amount. Remaining: {remaining}");

        var payment = new Payment
        {
            ContractId = contract.Id,
            CustomerId = contract.CustomerId,
            Amount = dto.Amount,
            PaymentDate = now,
            IsRefunded = false
        };
        _context.Payments.Add(payment);

        decimal totalAfter = alreadyPaid + dto.Amount;
        if (totalAfter == contract.Price)
            contract.IsSigned = true;

        await _context.SaveChangesAsync();
        return payment;
    }
}