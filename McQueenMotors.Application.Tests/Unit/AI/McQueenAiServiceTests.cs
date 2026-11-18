
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using McQueenMotors.API.Services;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Enums;
using Microsoft.Extensions.AI;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.AI;

public class McQueenAiServiceTests
{
    // Opret chatservicen med falske afhængigheder.
    // Strict betyder, at testen fejler, hvis Ollama
    // bliver kaldt uventet.
    private static McQueenAiService CreateService(
        Mock<IReportService>? reports = null,
        Mock<ISaleService>? sales = null,
        Mock<ICarService>? cars = null,
        Mock<IAuthService>? auth = null)
    {
        var tools = new McQueenAiTools(
            (reports ?? new Mock<IReportService>()).Object,
            (sales ?? new Mock<ISaleService>()).Object,
            (cars ?? new Mock<ICarService>()).Object,
            (auth ?? new Mock<IAuthService>()).Object);

        var chatClient = new Mock<IChatClient>(
            MockBehavior.Strict);

        return new McQueenAiService(
            chatClient.Object,
            tools);
    }

    private static DateTime TodayInDenmark()
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            "Europe/Copenhagen");

        return TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            timeZone).Date;
    }

    // TEST 1 - Tomme spørgsmål skal afvises.
    [Fact]
    public async Task AskAsync_EmptyQuestion_ThrowsArgumentException()
    {
        // Arrange
        var service = CreateService();

        var request = new AiChatRequest
        {
            Question = "   "
        };

        // Act og Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AskAsync(request));
    }

    // TEST 2 - Maksimal længde er 1000 tegn.
    [Fact]
    public async Task AskAsync_QuestionTooLong_ThrowsArgumentException()
    {
        // Arrange
        var service = CreateService();

        var request = new AiChatRequest
        {
            Question = new string('A', 1001)
        };

        // Act og Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AskAsync(request));
    }

    // TEST 3 - Lagerbesvarelse bruger faktiske data.
    [Fact]
    public async Task AskAsync_InventoryQuestion_ReturnsCorrectCounts()
    {
        // Arrange
        var cars = new Mock<ICarService>();

        IEnumerable<CarDto> testCars = new List<CarDto>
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
        };

        cars.Setup(x => x.GetAllAsync())
            .ReturnsAsync(testCars);

        var service = CreateService(cars: cars);

        var request = new AiChatRequest
        {
            Question = "Hvor mange biler har vi på lager?"
        };

        // Act
        var answer = await service.AskAsync(request);

        // Assert
        Assert.Contains(
            "1 bil på lager",
            answer);

        Assert.Contains(
            "1 bil under klargøring",
            answer);

        Assert.Contains(
            "2 biler",
            answer);

        cars.Verify(
            x => x.GetAllAsync(),
            Times.Once);
    }

    // TEST 4 - AI'en må ikke forveksle
    // omsætning og fortjeneste.
    [Fact]
    public async Task AskAsync_RevenueQuestion_ReturnsRevenueNotProfit()
    {
        // Arrange
        var reports = new Mock<IReportService>();

        var today = TodayInDenmark();
        var firstDay = new DateTime(
            today.Year,
            today.Month,
            1);

        reports.Setup(x => x.GetReportAsync(
                firstDay,
                today))
            .ReturnsAsync(new ReportDto
            {
                TotalSoldCars = 1,
                TotalRevenue = 120000m,
                TotalCosts = 95000m,
                TotalProfit = 25000m
            });

        var service = CreateService(reports: reports);

        var request = new AiChatRequest
        {
            Question = "Hvad er vores omsætning denne måned?"
        };

        // Act
        var answer = await service.AskAsync(request);

        // Assert
        Assert.Contains(
            "Vores omsætning",
            answer);

        Assert.Contains(
            "120.000,00 kr.",
            answer);

        Assert.DoesNotContain(
            "25.000,00 kr.",
            answer);

        reports.Verify(
            x => x.GetReportAsync(firstDay, today),
            Times.Once);
    }

    // TEST 5 - Manglende periode skal afklares.
    [Fact]
    public async Task AskAsync_EmployeeRevenueWithoutPeriod_AsksForPeriod()
    {
        // Arrange
        var sales = new Mock<ISaleService>();
        var auth = new Mock<IAuthService>();

        var service = CreateService(
            sales: sales,
            auth: auth);

        var request = new AiChatRequest
        {
            Question = "Hvor meget har Hassan omsat for?"
        };

        // Act
        var answer = await service.AskAsync(request);

        // Assert
        Assert.Contains(
            "Hvilken periode",
            answer);

        Assert.Contains(
            "Hassans omsætning",
            answer);

        // Ingen data skal hentes før perioden er kendt.
        sales.Verify(
            x => x.GetAllAsync(),
            Times.Never);

        auth.Verify(
            x => x.GetEmployeesAsync(),
            Times.Never);
    }

    // TEST 6 - En kort opfølgning skal bruge
    // medarbejderen fra samtalehistorikken.
    [Fact]
    public async Task AskAsync_EmployeeFollowUp_UsesPreviousEmployee()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var sales = new Mock<ISaleService>();

        var today = TodayInDenmark();
        var firstDay = new DateTime(
            today.Year,
            today.Month,
            1);

        auth.Setup(x => x.GetEmployeesAsync())
            .ReturnsAsync(new List<EmployeeDto>
            {
                new EmployeeDto
                {
                    Id = "employee-1",
                    Name = "Hassan",
                    Role = "Employee"
                }
            });

        IEnumerable<SaleDto> testSales = new List<SaleDto>
        {
            new SaleDto
            {
                EmployeeId = "employee-1",
                SaleDate = firstDay,
                SalePrice = 80000m,
                Profit = 18000m
            }
        };

        sales.Setup(x => x.GetAllAsync())
            .ReturnsAsync(testSales);

        var service = CreateService(
            sales: sales,
            auth: auth);

        var request = new AiChatRequest
        {
            Question = "Denne måned",
            History = new List<AiChatTurn>
            {
                new AiChatTurn
                {
                    Role = "user",
                    Text = "Hvor meget har Hassan omsat for?"
                }
            }
        };

        // Act
        var answer = await service.AskAsync(request);

        // Assert
        Assert.Contains(
            "Hassan har omsat",
            answer);

        Assert.Contains(
            "80.000,00 kr.",
            answer);

        Assert.Contains(
            "1 bil",
            answer);

        sales.Verify(
            x => x.GetAllAsync(),
            Times.Once);
    }

    // TEST 7 - Chatten skal forstå en rangliste
    // baseret på fortjeneste.
    [Fact]
    public async Task AskAsync_ProfitRanking_ReturnsCorrectEmployee()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var sales = new Mock<ISaleService>();

        var today = TodayInDenmark();
        var firstDay = new DateTime(
            today.Year,
            today.Month,
            1);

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

        IEnumerable<SaleDto> testSales = new List<SaleDto>
        {
            // Hassan har den højeste omsætning.
            new SaleDto
            {
                EmployeeId = "employee-1",
                SaleDate = firstDay,
                SalePrice = 300000m,
                Profit = 10000m
            },

            // Sara har den højeste fortjeneste.
            new SaleDto
            {
                EmployeeId = "employee-2",
                SaleDate = firstDay,
                SalePrice = 100000m,
                Profit = 30000m
            }
        };

        sales.Setup(x => x.GetAllAsync())
            .ReturnsAsync(testSales);

        var service = CreateService(
            sales: sales,
            auth: auth);

        var request = new AiChatRequest
        {
            Question =
                "Hvem har højest fortjeneste denne måned?"
        };

        // Act
        var answer = await service.AskAsync(request);

        // Assert
        Assert.Contains(
            "Sara",
            answer);

        Assert.Contains(
            "højeste fortjeneste",
            answer);

        Assert.Contains(
            "30.000,00 kr.",
            answer);

        Assert.DoesNotContain(
            "Hassan",
            answer);
    }
}
