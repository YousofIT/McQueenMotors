using McQueenMotors.Application.Constants;using McQueenMotors.Application.DTOs;using McQueenMotors.Application.Interfaces;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;
namespace McQueenMotors.API.Controllers;

[ApiController]
[Route("api/[controller]")]public class AuthController : ControllerBase{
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
            return Unauthorized("Forkert email eller adgangskode.");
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
}
 