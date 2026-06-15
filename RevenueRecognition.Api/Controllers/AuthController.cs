using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Api.Auth;
using RevenueRecognition.Core.DTOs.Auth;
using RevenueRecognition.Core.Services;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly TokenService _tokenService;

    public AuthController(AuthService authService, TokenService tokenService)
    {
        _authService = authService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var employee = await _authService.RegisterAsync(dto);
        return Ok(new { employee.Id, employee.Login, employee.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var employee = await _authService.ValidateCredentialsAsync(dto);
        var token = _tokenService.GenerateToken(employee);
        return Ok(new { token });
    }
}