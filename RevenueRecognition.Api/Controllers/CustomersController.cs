using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Core.DTOs.Customers;
using RevenueRecognition.Core.Services;

namespace RevenueRecognition.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpPost("individual")]
    public async Task<IActionResult> AddIndividual(CreateIndividualCustomerDto dto)
    {
        var customer = await _customerService.AddIndividualAsync(dto);
        return Ok(new { customer.Id });
    }

    [HttpPost("company")]
    public async Task<IActionResult> AddCompany(CreateCompanyCustomerDto dto)
    {
        var customer = await _customerService.AddCompanyAsync(dto);
        return Ok(new { customer.Id });
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
    {
        await _customerService.UpdateAsync(id, dto);
        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }
}