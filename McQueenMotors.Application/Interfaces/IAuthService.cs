
using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);

    Task<bool> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);

    Task<List<EmployeeDto>> GetEmployeesAsync();

    Task<List<EmployeeDto>> GetActiveEmployeesAsync();

    Task<EmployeeDto?> GetEmployeeByIdAsync(string employeeId);

    Task<bool> SetEmployeeActiveStatusAsync(
        string employeeId,
        bool isActive);
}
