using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Core.DTOs.Products;
using RevenueRecognition.Core.Services;
using Microsoft.AspNetCore.Authorization;

namespace RevenueRecognition.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SoftwareController : ControllerBase
{
    private readonly SoftwareService _softwareService;

    public SoftwareController(SoftwareService softwareService)
    {
        _softwareService = softwareService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _softwareService.GetAllAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> AddSoftware(CreateSoftwareDto dto)
    {
        var software = await _softwareService.AddSoftwareAsync(dto);
        return Ok(new { software.Id });
    }

    [HttpPost("discount")]
    public async Task<IActionResult> AddDiscount(CreateDiscountDto dto)
    {
        var discount = await _softwareService.AddDiscountAsync(dto);
        return Ok(new { discount.Id });
    }
}