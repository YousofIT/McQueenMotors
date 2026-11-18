
using McQueenMotors.Application.Constants;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace McQueenMotors.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(
        LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);

        if (result is null)
        {
            return Unauthorized(
                "Forkert brugernavn, e-mail eller adgangskode.");
        }

        return Ok(result);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpPost("employees")]
    public async Task<IActionResult> CreateEmployee(
        CreateEmployeeDto createEmployeeDto)
    {
        var success =
            await _authService.CreateEmployeeAsync(createEmployeeDto);

        if (!success)
        {
            return BadRequest(
                "Medarbejderen kunne ikke oprettes.");
        }

        return Ok("Medarbejderen er oprettet.");
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpGet("employees")]
    public async Task<ActionResult<List<EmployeeDto>>> GetEmployees()
    {
        var employees = await _authService.GetEmployeesAsync();

        return Ok(employees);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpGet("employees/active")]
    public async Task<ActionResult<List<EmployeeDto>>> GetActiveEmployees()
    {
        var employees = await _authService.GetActiveEmployeesAsync();

        return Ok(employees);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpGet("employees/{employeeId}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployeeById(
        string employeeId)
    {
        var employee = await _authService.GetEmployeeByIdAsync(employeeId);

        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpPatch("employees/{employeeId}/status")]
    public async Task<IActionResult> SetEmployeeStatus(
        string employeeId,
        [FromBody] bool isActive)
    {
        var success = await _authService.SetEmployeeActiveStatusAsync(
            employeeId,
            isActive);

        if (!success)
        {
            return BadRequest(
                "Medarbejderens status kunne ikke ændres.");
        }

        return NoContent();
    }
}
