using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Models.Auth;
using RevenueRecognition.Core.Models.Contracts;
using RevenueRecognition.Core.Models.Customers;
using RevenueRecognition.Core.Models.Products;

namespace RevenueRecognition.Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<IndividualCustomer> IndividualCustomers { get; set; } = null!;
    public DbSet<CompanyCustomer> CompanyCustomers { get; set; } = null!;

    public DbSet<Software> Software { get; set; } = null!;
    public DbSet<Discount> Discounts { get; set; } = null!;

    public DbSet<Contract> Contracts { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;

    public DbSet<Employee> Employees { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasDiscriminator<string>("CustomerType")
            .HasValue<IndividualCustomer>("Individual")
            .HasValue<CompanyCustomer>("Company");

        modelBuilder.Entity<Software>()
            .Property(s => s.YearlyLicensePrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Discount>()
            .Property(d => d.Value)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Contract>()
            .Property(c => c.Price)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasColumnType("decimal(18,2)");
    }
}