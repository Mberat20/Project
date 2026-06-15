using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Contracts;
using RevenueRecognition.Core.Models.Customers;
using RevenueRecognition.Core.Models.Products;
using RevenueRecognition.Core.Services;
using Xunit;

namespace RevenueRecognition.Tests;

public class ContractServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private async Task<(int customerId, int softwareId)> SeedAsync(AppDbContext context)
    {
        var customer = new IndividualCustomer
        {
            FirstName = "Test",
            LastName = "User",
            Pesel = "12345678901",
            Address = "Test Address",
            Email = "test@test.com",
            PhoneNumber = "123456789"
        };
        var software = new Software
        {
            Name = "TestSoft",
            Description = "Desc",
            CurrentVersion = "1.0",
            Category = "Finance",
            YearlyLicensePrice = 5000m
        };

        context.IndividualCustomers.Add(customer);
        context.Software.Add(software);
        await context.SaveChangesAsync();

        return (customer.Id, software.Id);
    }

    [Fact]
    public async Task CreateContract_CalculatesCorrectPrice_WithSupportYears()
    {
        var context = CreateContext();
        var (customerId, softwareId) = await SeedAsync(context);
        var service = new ContractService(context);

        var dto = new CreateContractDto
        {
            CustomerId = customerId,
            SoftwareId = softwareId,
            SoftwareVersion = "1.0",
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(10),
            SupportYears = 2
        };

        var contract = await service.CreateContractAsync(dto);

        Assert.Equal(7000m, contract.Price);
    }

    [Fact]
    public async Task CreateContract_Throws_WhenDurationTooShort()
    {
        var context = CreateContext();
        var (customerId, softwareId) = await SeedAsync(context);
        var service = new ContractService(context);

        var dto = new CreateContractDto
        {
            CustomerId = customerId,
            SoftwareId = softwareId,
            SoftwareVersion = "1.0",
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(1),
            SupportYears = 0
        };

        await Assert.ThrowsAsync<Exception>(() => service.CreateContractAsync(dto));
    }

    [Fact]
    public async Task CreateContract_Throws_WhenDurationTooLong()
    {
        var context = CreateContext();
        var (customerId, softwareId) = await SeedAsync(context);
        var service = new ContractService(context);

        var dto = new CreateContractDto
        {
            CustomerId = customerId,
            SoftwareId = softwareId,
            SoftwareVersion = "1.0",
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(40),
            SupportYears = 0
        };

        await Assert.ThrowsAsync<Exception>(() => service.CreateContractAsync(dto));
    }
}