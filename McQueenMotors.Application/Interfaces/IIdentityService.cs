using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IIdentityService
{
    Task<AuthenticatedUserDto?> ValidateUserAsync(
        string email,
        string password);

    Task<bool> CreateEmployeeAsync(
        CreateEmployeeDto createEmployeeDto);
}