
using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IIdentityService
{
    Task<AuthenticatedUserDto?> ValidateUserAsync(
        string email,
        string password);

    Task<bool> CreateEmployeeAsync(
        CreateEmployeeDto createEmployeeDto);

    Task<List<EmployeeDto>> GetEmployeesAsync();

    Task<List<EmployeeDto>> GetActiveEmployeesAsync();

    Task<bool> IsActiveEmployeeAsync(string employeeId);

    Task<bool> SetEmployeeActiveStatusAsync(
        string employeeId,
        bool isActive);
}
