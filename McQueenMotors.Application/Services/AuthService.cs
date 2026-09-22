using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            user.Role);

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
}