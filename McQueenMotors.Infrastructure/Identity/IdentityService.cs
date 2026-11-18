
using McQueenMotors.Application.Constants;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace McQueenMotors.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<AuthenticatedUserDto?> ValidateUserAsync(
        string email,
        string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = await _userManager.FindByNameAsync(email);
        }

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var passwordIsValid =
            await _userManager.CheckPasswordAsync(user, password);

        if (!passwordIsValid)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault();

        if (role is null)
        {
            return null;
        }

        return new AuthenticatedUserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email ?? string.Empty,
            Role = role,
            SecurityStamp = user.SecurityStamp ?? string.Empty,
            MustChangePassword = user.MustChangePassword
        };
    }

    public async Task<bool> CreateEmployeeAsync(
        CreateEmployeeDto createEmployeeDto)
    {
        var username = createEmployeeDto.UserName.Trim();
        var email = createEmployeeDto.Email.Trim();

        if (username.Length < 3 ||
            username.Length > 50 ||
            username.Contains('@'))
        {
            return false;
        }

        var existingEmail =
            await _userManager.FindByEmailAsync(email);

        if (existingEmail is not null)
        {
            return false;
        }

        var existingUsername =
            await _userManager.FindByNameAsync(username);

        if (existingUsername is not null)
        {
            return false;
        }

        var numbers = await _dbContext.Database
            .SqlQueryRaw<int>(
                "SELECT NEXT VALUE FOR dbo.EmployeeNumberSequence AS Value")
            .ToListAsync();

        var user = new ApplicationUser
        {
            Name = createEmployeeDto.Name,
            UserName = username,
            Email = email,
            EmployeeNumber = numbers.Single(),
            IsActive = true,
            MustChangePassword = false
        };

        var result = await _userManager.CreateAsync(
            user,
            createEmployeeDto.Password);

        if (!result.Succeeded)
        {
            return false;
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            UserRoles.Employee);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return false;
        }

        return true;
    }

    public async Task<List<EmployeeDto>> GetEmployeesAsync()
    {
        var users = await _userManager.Users.ToListAsync();

        var employees = new List<EmployeeDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            employees.Add(new EmployeeDto
            {
                Id = user.Id,
                Name = user.Name,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? "Ingen rolle",
                EmployeeNumber = user.EmployeeNumber,
                IsActive = user.IsActive
            });
        }

        return employees;
    }

    public async Task<List<EmployeeDto>> GetActiveEmployeesAsync()
    {
        var users = await _userManager.GetUsersInRoleAsync(
            UserRoles.Employee);

        return users
            .Where(user => user.IsActive)
            .OrderBy(user => user.EmployeeNumber)
            .Select(user => new EmployeeDto
            {
                Id = user.Id,
                Name = user.Name,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Role = UserRoles.Employee,
                EmployeeNumber = user.EmployeeNumber,
                IsActive = true
            })
            .ToList();
    }

    public async Task<bool> IsActiveEmployeeAsync(
        string employeeId)
    {
        var user = await _userManager.FindByIdAsync(employeeId);

        if (user is null || !user.IsActive)
        {
            return false;
        }

        return await _userManager.IsInRoleAsync(
            user,
            UserRoles.Employee);
    }

    public async Task<bool> SetEmployeeActiveStatusAsync(
        string employeeId,
        bool isActive)
    {
        var user = await _userManager.FindByIdAsync(employeeId);

        if (user is null)
        {
            return false;
        }

        if (!await _userManager.IsInRoleAsync(
            user,
            UserRoles.Employee))
        {
            return false;
        }

        if (user.IsActive == isActive)
        {
            return true;
        }

        user.IsActive = isActive;

        var result = await _userManager.UpdateAsync(user);

        return result.Succeeded;
    }
}
