
using System.Security.Claims;
using System.Security.Cryptography;
using McQueenMotors.Application.Constants;
using McQueenMotors.Infrastructure.Data;
using McQueenMotors.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace McQueenMotors.API.Controllers;

[ApiController]
[Route("api/password")]
[Authorize]
public class PasswordController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _dbContext;

    public PasswordController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    // Administrator nulstiller en medarbejders adgangskode.
    [HttpPost("employees/{employeeId}/reset")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> ResetEmployeePassword(
        string employeeId,
        [FromBody] AdminResetPasswordRequest request)
    {
        var adminId = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(adminId))
        {
            return Unauthorized();
        }

        var admin = await _userManager.FindByIdAsync(adminId);

        if (admin is null ||
            string.IsNullOrWhiteSpace(request.AdminPassword) ||
            !await _userManager.CheckPasswordAsync(
                admin, request.AdminPassword))
        {
            return BadRequest(
                "Administratorens adgangskode er forkert.");
        }

        var employee = await _userManager.FindByIdAsync(employeeId);

        if (employee is null ||
            !await _userManager.IsInRoleAsync(
                employee, UserRoles.Employee))
        {
            return NotFound("Medarbejderen blev ikke fundet.");
        }

        var temporaryPassword = GenerateTemporaryPassword();

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        var resetToken =
            await _userManager.GeneratePasswordResetTokenAsync(employee);

        var resetResult = await _userManager.ResetPasswordAsync(
            employee,
            resetToken,
            temporaryPassword);

        if (!resetResult.Succeeded)
        {
            return BadRequest(
                "Adgangskoden kunne ikke nulstilles.");
        }

        employee.MustChangePassword = true;

        var updateResult = await _userManager.UpdateAsync(employee);

        if (!updateResult.Succeeded)
        {
            return StatusCode(
                500,
                "Status for adgangskodeændring kunne ikke gemmes.");
        }

        await transaction.CommitAsync();

        // Adgangskoden må ikke caches af browseren.
        Response.Headers["Cache-Control"] = "no-store";

        return Ok(new ResetEmployeePasswordResponse
        {
            TemporaryPassword = temporaryPassword
        });
    }

    // Medarbejderen ændrer sin adgangskode.
    [HttpPost("change")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
            string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return BadRequest("Udfyld begge adgangskoder.");
        }

        if (request.CurrentPassword == request.NewPassword)
        {
            return BadRequest(
                "Den nye adgangskode skal være anderledes end den gamle.");
        }

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        var result = await _userManager.ChangePasswordAsync(
            user,
            request.CurrentPassword,
            request.NewPassword);

        if (!result.Succeeded)
        {
            return BadRequest(
                "Adgangskoden kunne ikke ændres. " +
                "Kontrollér den nuværende kode og adgangskodekravene.");
        }

        user.MustChangePassword = false;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return StatusCode(
                500,
                "Adgangskodeændringen kunne ikke gemmes.");
        }

        await transaction.CommitAsync();

        // Den tidligere JWT er nu ugyldig.
        return NoContent();
    }

    // Sikker tilfældig adgangskode.
    private static string GenerateTemporaryPassword()
    {
        const string uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lowercase = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";

        const string all = uppercase + lowercase + digits;

        var characters = new char[14];

        // Sikrer mindst et stort bogstav, et lille bogstav og et tal.
        characters[0] = uppercase[
            RandomNumberGenerator.GetInt32(uppercase.Length)];

        characters[1] = lowercase[
            RandomNumberGenerator.GetInt32(lowercase.Length)];

        characters[2] = digits[
            RandomNumberGenerator.GetInt32(digits.Length)];

        for (int i = 3; i < characters.Length; i++)
        {
            characters[i] = all[
                RandomNumberGenerator.GetInt32(all.Length)];
        }

        // Bland tegnene i tilfældig rækkefølge.
        for (int i = characters.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);

            (characters[i], characters[j]) =
                (characters[j], characters[i]);
        }

        return new string(characters);
    }
}

public class AdminResetPasswordRequest
{
    public string AdminPassword { get; set; } = string.Empty;
}

public class ResetEmployeePasswordResponse
{
    public string TemporaryPassword { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;
}
