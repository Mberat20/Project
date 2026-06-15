using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Contracts;
using RevenueRecognition.Core.Models.Contracts;
using RevenueRecognition.Core.Models.Customers;
using RevenueRecognition.Core.Models.Products;
using RevenueRecognition.Core.Services;
using Xunit;

namespace RevenueRecognition.Tests;

public class PaymentServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private async Task<int> SeedContractAsync(AppDbContext context, decimal price)
    {
        var customer = new IndividualCustomer
        {
            FirstName = "Test",
            LastName = "User",
            Pesel = "12345678901",
            Address = "Address",
            Email = "test@test.com",
            PhoneNumber = "123456789"
        };
        context.IndividualCustomers.Add(customer);
        await context.SaveChangesAsync();

        var contract = new Contract
        {
            CustomerId = customer.Id,
            SoftwareId = 1,
            SoftwareVersion = "1.0",
            StartDate = DateTime.Now.AddDays(-1),
            EndDate = DateTime.Now.AddDays(10),
            SupportYears = 0,
            Price = price,
            IsSigned = false
        };
        context.Contracts.Add(contract);
        await context.SaveChangesAsync();

        return contract.Id;
    }

    [Fact]
    public async Task FullPayment_SignsContract()
    {
        var context = CreateContext();
        var contractId = await SeedContractAsync(context, 5000m);
        var service = new PaymentService(context);

        await service.PayAsync(new CreatePaymentDto { ContractId = contractId, Amount = 5000m });

        var contract = await context.Contracts.FindAsync(contractId);
        Assert.True(contract!.IsSigned);
    }

    [Fact]
    public async Task PartialPayment_DoesNotSignContract()
    {
        var context = CreateContext();
        var contractId = await SeedContractAsync(context, 5000m);
        var service = new PaymentService(context);

        await service.PayAsync(new CreatePaymentDto { ContractId = contractId, Amount = 2000m });

        var contract = await context.Contracts.FindAsync(contractId);
        Assert.False(contract!.IsSigned);
    }

    [Fact]
    public async Task Payment_Throws_WhenAmountExceedsRemaining()
    {
        var context = CreateContext();
        var contractId = await SeedContractAsync(context, 5000m);
        var service = new PaymentService(context);

        await Assert.ThrowsAsync<Exception>(() =>
            service.PayAsync(new CreatePaymentDto { ContractId = contractId, Amount = 6000m }));
    }
}