using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Customers;
using RevenueRecognition.Core.Models.Customers;

namespace RevenueRecognition.Core.Services;

public class CustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IndividualCustomer> AddIndividualAsync(CreateIndividualCustomerDto dto)
    {
        var customer = new IndividualCustomer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Pesel = dto.Pesel,
            Address = dto.Address,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        _context.IndividualCustomers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<CompanyCustomer> AddCompanyAsync(CreateCompanyCustomerDto dto)
    {
        var customer = new CompanyCustomer
        {
            CompanyName = dto.CompanyName,
            Krs = dto.Krs,
            Address = dto.Address,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };

        _context.CompanyCustomers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        if (customer == null)
            throw new Exception("Customer not found");

        customer.Address = dto.Address;
        customer.Email = dto.Email;
        customer.PhoneNumber = dto.PhoneNumber;

        if (customer is IndividualCustomer individual)
        {
            if (dto.FirstName != null) individual.FirstName = dto.FirstName;
            if (dto.LastName != null) individual.LastName = dto.LastName;
        }
        else if (customer is CompanyCustomer company)
        {
            if (dto.CompanyName != null) company.CompanyName = dto.CompanyName;
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        if (customer == null)
            throw new Exception("Customer not found");

        if (customer is CompanyCustomer)
            throw new Exception("Company data cannot be deleted");

        var individual = (IndividualCustomer)customer;
        individual.IsDeleted = true;
        individual.FirstName = "DELETED";
        individual.LastName = "DELETED";
        individual.Address = "DELETED";
        individual.Email = "DELETED";
        individual.PhoneNumber = "DELETED";

        await _context.SaveChangesAsync();
    }
}