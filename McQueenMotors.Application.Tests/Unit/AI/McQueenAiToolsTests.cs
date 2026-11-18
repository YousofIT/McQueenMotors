
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Enums;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.AI;

public class McQueenAiToolsTests
{
    // Opret AI-værktøjerne med falske services.
    // Testene bruger ikke den rigtige database eller Ollama.
    private static McQueenAiTools CreateTools(
        Mock<IReportService>? reports = null,
        Mock<ISaleService>? sales = null,
        Mock<ICarService>? cars = null,
        Mock<IAuthService>? auth = null)
    {
        return new McQueenAiTools(
            (reports ?? new Mock<IReportService>()).Object,
            (sales ?? new Mock<ISaleService>()).Object,
            (cars ?? new Mock<ICarService>()).Object,
            (auth ?? new Mock<IAuthService>()).Object);
    }

    // TEST 1 - Økonomiske oplysninger
    [Fact]
    public async Task GetSalesSummary_ValidPeriod_ReturnsCorrectFinancialTotals()
    {
        // Arrange
        var reports = new Mock<IReportService>();

        var from = new DateTime(2026, 11, 1);
        var to = new DateTime(2026, 11, 30);

        reports.Setup(x => x.GetReportAsync(from, to))
            .ReturnsAsync(new ReportDto
            {
                TotalSoldCars = 2,
                TotalRevenue = 240000m,
                TotalCosts = 180000m,
                TotalProfit = 60000m
            });

        var tools = CreateTools(reports: reports);

        // Act
        var result = await tools.GetSalesSummary(
            "2026-11-01",
            "2026-11-30");

        var data = JsonSerializer.SerializeToElement(result);

        // Assert
        Assert.Equal(
            2,
            data.GetProperty("TotalSoldCars").GetInt32());

        Assert.Equal(
            240000m,
            data.GetProperty("TotalRevenue").GetDecimal());

        Assert.Equal(
            180000m,
            data.GetProperty("TotalCosts").GetDecimal());

        Assert.Equal(
            60000m,
            data.GetProperty("TotalProfit").GetDecimal());

        reports.Verify(
            x => x.GetReportAsync(from, to),
            Times.Once);
    }

    // TEST 2 - Ugyldigt datointerval
    [Fact]
    public async Task GetSalesSummary_EndBeforeStart_ReturnsError()
    {
        // Arrange
        var reports = new Mock<IReportService>();
        var tools = CreateTools(reports: reports);

        // Act
        var result = await tools.GetSalesSummary(
            "2026-11-30",
            "2026-11-01");

        var data = JsonSerializer.SerializeToElement(result);

        // Assert
        Assert.True(data.TryGetProperty("Error", out _));

        // En ugyldig periode må ikke sende en forespørgsel
        // videre til rapportservicen.
        reports.Verify(
            x => x.GetReportAsync(
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()),
            Times.Never);
    }

    // TEST 3 - Solgte biler må ikke tælles som lager
    [Fact]
    public async Task GetInventory_SoldCars_AreExcludedFromAvailableCars()
    {
        // Arrange
        var cars = new Mock<ICarService>();

        cars.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<CarDto>
            {
                new CarDto
                {
                    Id = 1,
                    Brand = "BMW",
                    Model = "320i",
                    RegistrationNumber = "AA12345",
                    Status = CarStatus.InStock
                },
                new CarDto
                {
                    Id = 2,
                    Brand = "Audi",
                    Model = "A4",
                    RegistrationNumber = "BB12345",
                    Status = CarStatus.InPreparation
                },
                new CarDto
                {
                    Id = 3,
                    Brand = "Toyota",
                    Model = "Corolla",
                    RegistrationNumber = "CC12345",
                    Status = CarStatus.Sold
                }
            });

        var tools = CreateTools(cars: cars);

        // Act
        var result = await tools.GetInventory();
        var data = JsonSerializer.SerializeToElement(result);

        // Assert
        Assert.Equal(
            1,
            data.GetProperty("InStockCount").GetInt32());

        Assert.Equal(
            1,
            data.GetProperty("InPreparationCount").GetInt32());

        Assert.Equal(
            2,
            data.GetProperty("MatchingAvailableCars").GetInt32());

        var availableCars = data
            .GetProperty("Cars")
            .EnumerateArray()
            .ToList();

        Assert.Equal(2, availableCars.Count);

        Assert.DoesNotContain(
            availableCars,
            car => car.GetProperty("RegistrationNumber")
                .GetString() == "CC12345");
    }

    // TEST 4 - Korrekte medarbejdertal og inklusiv slutdato
    [Fact]
    public async Task GetEmployeeSales_ValidPeriod_CalculatesCorrectTotals()
    {
        // Arrange
        var sales = new Mock<ISaleService>();
        var auth = new Mock<IAuthService>();

        auth.Setup(x => x.GetEmployeesAsync())
            .ReturnsAsync(new List<EmployeeDto>
            {
                new EmployeeDto
                {
                    Id = "employee-1",
                    Name = "Hassan",
                    Role = "Employee"
                },
                new EmployeeDto
                {
                    Id = "employee-2",
                    Name = "Sara",
                    Role = "Employee"
                }
            });

        sales.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<SaleDto>
            {
                new SaleDto
                {
                    EmployeeId = "employee-1",
                    SaleDate = new DateTime(2026, 11, 1),
                    SalePrice = 120000m,
                    Profit = 20000m
                },
                new SaleDto
                {
                    EmployeeId = "employee-1",
                    SaleDate = new DateTime(
                        2026, 11, 30, 23, 30, 0),
                    SalePrice = 90000m,
                    Profit = 10000m
                },
                // Uden for perioden.
                new SaleDto
                {
                    EmployeeId = "employee-1",
                    SaleDate = new DateTime(2026, 12, 1),
                    SalePrice = 500000m,
                    Profit = 100000m
                },
                // En anden medarbejders salg.
                new SaleDto
                {
                    EmployeeId = "employee-2",
                    SaleDate = new DateTime(2026, 11, 15),
                    SalePrice = 300000m,
                    Profit = 50000m
                }
            });

        var tools = CreateTools(
            sales: sales,
            auth: auth);

        // Act
        var result = await tools.GetEmployeeSales(
            "Hassan",
            "2026-11-01",
            "2026-11-30");

        var data = JsonSerializer.SerializeToElement(result);

        // Assert
        Assert.Equal(
            "Hassan",
            data.GetProperty("Employee").GetString());

        Assert.Equal(
            2,
            data.GetProperty("CarsSold").GetInt32());

        Assert.Equal(
            210000m,
            data.GetProperty("Revenue").GetDecimal());

        Assert.Equal(
            180000m,
            data.GetProperty("TotalCosts").GetDecimal());

        Assert.Equal(
            30000m,
            data.GetProperty("Profit").GetDecimal());
    }

    // TEST 5 - Fortjeneste må ikke forveksles med omsætning
    [Fact]
    public async Task GetEmployeeRanking_ByProfit_RanksCorrectEmployeeFirst()
    {
        // Arrange
        var sales = new Mock<ISaleService>();
        var auth = new Mock<IAuthService>();

        auth.Setup(x => x.GetEmployeesAsync())
            .ReturnsAsync(new List<EmployeeDto>
            {
                new EmployeeDto
                {
                    Id = "employee-1",
                    Name = "Hassan",
                    Role = "Employee"
                },
                new EmployeeDto
                {
                    Id = "employee-2",
                    Name = "Sara",
                    Role = "Employee"
                }
            });

        sales.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<SaleDto>
            {
                // Hassan har større omsætning.
                new SaleDto
                {
                    EmployeeId = "employee-1",
                    SaleDate = new DateTime(2026, 11, 10),
                    SalePrice = 300000m,
                    Profit = 10000m
                },
                // Sara har større fortjeneste.
                new SaleDto
                {
                    EmployeeId = "employee-2",
                    SaleDate = new DateTime(2026, 11, 20),
                    SalePrice = 100000m,
                    Profit = 30000m
                }
            });

        var tools = CreateTools(
            sales: sales,
            auth: auth);

        // Act
        var result = await tools.GetEmployeeRanking(
            "2026-11-01",
            "2026-11-30",
            "profit");

        var data = JsonSerializer.SerializeToElement(result);

        var employees = data.GetProperty("Employees")
            .EnumerateArray()
            .ToList();

        // Assert
        Assert.Equal(2, employees.Count);

        Assert.Equal(
            "profit",
            data.GetProperty("SortedBy").GetString());

        Assert.Equal(
            "Sara",
            employees[0].GetProperty("Name").GetString());

        Assert.Equal(
            30000m,
            employees[0].GetProperty("Profit").GetDecimal());

        Assert.Equal(
            "Hassan",
            employees[1].GetProperty("Name").GetString());
    }

    // TEST 6 - Systemet må ikke gætte mellem medarbejdere
    [Fact]
    public async Task GetEmployeeSales_AmbiguousName_ReturnsError()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var sales = new Mock<ISaleService>();

        auth.Setup(x => x.GetEmployeesAsync())
            .ReturnsAsync(new List<EmployeeDto>
            {
                new EmployeeDto
                {
                    Id = "employee-1",
                    Name = "Ali Hassan"
                },
                new EmployeeDto
                {
                    Id = "employee-2",
                    Name = "Ali Omar"
                }
            });

        var tools = CreateTools(
            auth: auth,
            sales: sales);

        // Act
        var result = await tools.GetEmployeeSales(
            "Ali",
            "2026-11-01",
            "2026-11-30");

        var data = JsonSerializer.SerializeToElement(result);

        // Assert
        Assert.True(data.TryGetProperty(
            "Error", out var error));

        Assert.Contains(
            "Flere medarbejdere",
            error.GetString()!);

        // Ingen salg må hentes, før navnet er afklaret.
        sales.Verify(
            x => x.GetAllAsync(),
            Times.Never);
    }
}
