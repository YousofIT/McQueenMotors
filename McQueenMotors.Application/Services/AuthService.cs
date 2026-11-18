
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;

namespace McQueenMotors.Application.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IIdentityService identityService,
        ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var user = await _identityService.ValidateUserAsync(
            loginDto.Email,
            loginDto.Password);

        if (user is null)
        {
            return null;
        }

        var token = _tokenService.CreateToken(
            user.Id,
            user.Name,
            user.Email,
            user.Role,
            user.SecurityStamp,
            user.MustChangePassword);

        return new LoginResponseDto
        {
            Token = token,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<bool> CreateEmployeeAsync(
        CreateEmployeeDto createEmployeeDto)
    {
        return await _identityService.CreateEmployeeAsync(
            createEmployeeDto);
    }

    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        return await _identityService.GetEmployeesAsync();
    }

    public async Task<List<EmployeeDto>> GetActiveEmployeesAsync()
    {
        return await _identityService.GetActiveEmployeesAsync();
    }

    public async Task<EmployeeDto?> GetEmployeeByIdAsync(
        string employeeId)
    {
        var employees = await _identityService.GetEmployeesAsync();

        return employees.FirstOrDefault(
            employee => employee.Id == employeeId);
    }

    public async Task<bool> SetEmployeeActiveStatusAsync(
        string employeeId,
        bool isActive)
    {
        return await _identityService.SetEmployeeActiveStatusAsync(
            employeeId,
            isActive);
    }
}
