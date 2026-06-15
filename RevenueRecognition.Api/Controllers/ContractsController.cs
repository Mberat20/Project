using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Core.DTOs.Contracts;
using RevenueRecognition.Core.Services;
using Microsoft.AspNetCore.Authorization;

namespace RevenueRecognition.Api.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly ContractService _contractService;
    private readonly PaymentService _paymentService;

    public ContractsController(ContractService contractService, PaymentService paymentService)
    {
        _contractService = contractService;
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateContractDto dto)
    {
        var contract = await _contractService.CreateContractAsync(dto);
        return Ok(new { contract.Id, contract.Price });
    }

    [HttpPost("payment")]
    public async Task<IActionResult> Pay(CreatePaymentDto dto)
    {
        var payment = await _paymentService.PayAsync(dto);
        return Ok(new { payment.Id, payment.Amount });
    }
}