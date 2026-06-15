using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Core.Services;
using Microsoft.AspNetCore.Authorization;

namespace RevenueRecognition.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RevenueController : ControllerBase
{
    private readonly RevenueService _revenueService;

    public RevenueController(RevenueService revenueService)
    {
        _revenueService = revenueService;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] int? softwareId, [FromQuery] string? currency)
    {
        var result = await _revenueService.GetCurrentRevenueAsync(softwareId, currency);
        return Ok(new { revenue = result, currency = currency ?? "PLN" });
    }

    [HttpGet("predicted")]
    public async Task<IActionResult> GetPredicted([FromQuery] int? softwareId, [FromQuery] string? currency)
    {
        var result = await _revenueService.GetPredictedRevenueAsync(softwareId, currency);
        return Ok(new { revenue = result, currency = currency ?? "PLN" });
    }
}