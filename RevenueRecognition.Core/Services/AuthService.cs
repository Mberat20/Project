using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Core.Data;
using RevenueRecognition.Core.DTOs.Auth;
using RevenueRecognition.Core.Models.Auth;

namespace RevenueRecognition.Core.Services;

public class AuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Employee> RegisterAsync(RegisterDto dto)
    {
        var exists = await _context.Employees.AnyAsync(e => e.Login == dto.Login);
        if (exists)
            throw new Exception("Login already taken");

        if (dto.Role != "admin" && dto.Role != "user")
            throw new Exception("Role must be 'admin' or 'user'");

        var employee = new Employee
        {
            Login = dto.Login,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee> ValidateCredentialsAsync(LoginDto dto)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Login == dto.Login);
        if (employee == null || !BCrypt.Net.BCrypt.Verify(dto.Password, employee.PasswordHash))
            throw new Exception("Invalid login or password");

        return employee;
    }
}