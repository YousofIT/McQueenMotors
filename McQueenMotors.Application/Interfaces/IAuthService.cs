using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;

namespace McQueenMotors.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);

    Task<bool> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);
}