using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.Constants;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace McQueenMotors.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AuthenticatedUserDto?> ValidateUserAsync(
        string email,
        string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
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
            Role = role
        };
    }

    public async Task<bool> CreateEmployeeAsync(
        CreateEmployeeDto createEmployeeDto)
    {
        var existingUser =
            await _userManager.FindByEmailAsync(
                createEmployeeDto.Email);

        if (existingUser is not null)
        {
            return false;
        }

        var user = new ApplicationUser
        {
            Name = createEmployeeDto.Name,
            UserName = createEmployeeDto.Email,
            Email = createEmployeeDto.Email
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
}