
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using McQueenMotors.API.Controllers;
using McQueenMotors.Application.Constants;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Infrastructure.Data;
using McQueenMotors.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace McQueenMotors.Application.Tests.API.Authentication;

public class AuthorizationTests : IDisposable
{
    private readonly string _databasePath;
    private readonly WebApplicationFactory<AuthController> _factory;
    private readonly HttpClient _client;

    public AuthorizationTests()
    {
        // Midlertidig testdatabase.
        // Vi bruger IKKE den rigtige McQueenMotors-database.
        _databasePath = Path.Combine(
            Path.GetTempPath(),
            $"mcqueen-auth-{Guid.NewGuid():N}.db");

        // Pooling=False hjælper med at undgå låste databasefiler.
        var connectionString =
            $"Data Source={_databasePath};Pooling=False";

        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connectionString)
                .Options;

        using (var database = new ApplicationDbContext(options))
        {
            database.Database.EnsureCreated();
        }

        // Find API-projektet i solution.
        var apiFolder = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "McQueenMotors.API"));

        // Start API'et i hukommelsen.
        _factory = new WebApplicationFactory<AuthController>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseContentRoot(apiFolder);

                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<
                        DbContextOptions<ApplicationDbContext>>();

                    services.AddDbContext<ApplicationDbContext>(
                        options => options.UseSqlite(
                            connectionString));
                });
            });

        _client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    // TEST 1 - Authentication
    // En bruger uden token skal afvises med HTTP 401.
    [Fact]
    public async Task GetEmployees_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        // Vi sender ingen Authorization-header.

        // Act
        var response = await _client.GetAsync(
            "/api/auth/employees");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    // TEST 2 - Authorization
    // En medarbejder må ikke benytte Admin-endpoints.
    [Fact]
    public async Task GetEmployees_EmployeeRole_ReturnsForbidden()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<ITokenService>();

        // Opret en medarbejder i TEST-databasen.
        var employee = new ApplicationUser
        {
            UserName = "testemployee",
            Email = "employee@example.test",
            Name = "Test Employee",
            IsActive = true
        };

        var createResult = await userManager.CreateAsync(
            employee,
            "TestPassword123!");

        Assert.True(
            createResult.Succeeded,
            string.Join("; ",
                createResult.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(
            employee,
            UserRoles.Employee);

        Assert.True(roleResult.Succeeded);

        // Hent de opdaterede brugeroplysninger.
        var savedEmployee = await userManager.FindByIdAsync(
            employee.Id);

        Assert.NotNull(savedEmployee);

        // Opret et rigtigt JWT med rollen Employee.
        var token = tokenService.CreateToken(
            savedEmployee.Id,
            savedEmployee.Name,
            savedEmployee.Email!,
            UserRoles.Employee,
            savedEmployee.SecurityStamp!,
            false);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync(
            "/api/auth/employees");

        // Assert
        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    // Ryd op efter testene.
    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();

        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
