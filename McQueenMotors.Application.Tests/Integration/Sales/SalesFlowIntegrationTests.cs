using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using McQueenMotors.Infrastructure.Data;
using McQueenMotors.Infrastructure.Identity;
using McQueenMotors.Infrastructure.Repositories;
using McQueenMotors.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace McQueenMotors.Application.Tests.Integration.Sales;

public class SalesFlowIntegrationTests : IDisposable
{
    private const string EmployeeId = "test-employee-1";

    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly CarRepository _carRepository;
    private readonly SaleRepository _saleRepository;
    private readonly ExpenseRepository _expenseRepository;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly SaleService _saleService;

    public SalesFlowIntegrationTests()
    {
        // Hver test får sin egen midlertidige database.
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        // Medarbejderen skal eksistere på grund af foreign key.
        _context.Users.Add(new ApplicationUser
        {
            Id = EmployeeId,
            Name = "Testmedarbejder",
            UserName = "testmedarbejder",
            NormalizedUserName = "TESTMEDARBEJDER",
            Email = "test@example.com",
            EmployeeNumber = 1001,
            IsActive = true
        });

        _context.SaveChanges();

        _carRepository = new CarRepository(_context);
        _saleRepository = new SaleRepository(_context);
        _expenseRepository = new ExpenseRepository(_context);

        _identityServiceMock = new Mock<IIdentityService>();

        _identityServiceMock
            .Setup(service => service.IsActiveEmployeeAsync(EmployeeId))
            .ReturnsAsync(true);

        _saleService = new SaleService(
            _saleRepository,
            _carRepository,
            _identityServiceMock.Object);
    }

    [Fact]
    // Tester at salg, medarbejder, profit og bilstatus gemmes.
    public async Task CreateSale_SavesSaleAndCarStatus()
    {
        var car = await CreateCarAsync(true);

        var saleDto = new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        };

        var result = await _saleService.CreateAsync(saleDto);

        _context.ChangeTracker.Clear();

        var savedSale = await _saleRepository.GetByCarIdAsync(car.Id);
        var savedCar = await _carRepository.GetByIdAsync(car.Id);

        Assert.NotNull(result);
        Assert.NotNull(savedSale);
        Assert.NotNull(savedCar);

        Assert.Equal(15000m, savedSale.Profit);
        Assert.Equal(EmployeeId, savedSale.EmployeeId);
        Assert.Equal(CarStatus.Sold, savedCar.Status);
    }

    [Fact]
    // Samme bil må ikke sælges to gange.
    public async Task CreateSale_CarAlreadySold_DoesNotCreateAnotherSale()
    {
        var car = await CreateCarAsync();

        var saleDto = new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        };

        var firstSale = await _saleService.CreateAsync(saleDto);

        _context.ChangeTracker.Clear();

        var secondSale = await _saleService.CreateAsync(saleDto);

        Assert.NotNull(firstSale);
        Assert.Null(secondSale);
        Assert.Single(await _saleRepository.GetAllAsync());
    }

    [Fact]
    public async Task GetCar_WithExpenses_CalculatesTotalCost()
    {
        var car = await CreateCarAsync(true);

        _context.ChangeTracker.Clear();

        var carService = new CarService(
            _carRepository,
            new FileStorageService());

        var result = await carService.GetByIdAsync(car.Id);

        Assert.NotNull(result);
        Assert.Equal(55000m, result.TotalCost);
    }

    [Fact]
    // Sletning af et salg sætter bilen tilbage på lager.
    public async Task DeleteSale_RemovesSaleAndRestoresCarStatus()
    {
        var car = await CreateCarAsync();

        var saleDto = new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        };

        var sale = await _saleService.CreateAsync(saleDto);

        Assert.NotNull(sale);

        _context.ChangeTracker.Clear();

        var deleted = await _saleService.DeleteAsync(sale.Id);

        _context.ChangeTracker.Clear();

        var savedSale = await _saleRepository.GetByCarIdAsync(car.Id);
        var savedCar = await _carRepository.GetByIdAsync(car.Id);

        Assert.True(deleted);
        Assert.Null(savedSale);
        Assert.NotNull(savedCar);
        Assert.Equal(CarStatus.InStock, savedCar.Status);
    }

    [Fact]
    public async Task GetDashboard_AfterSale_ShowsCorrectTotals()
    {
        var car = await CreateCarAsync(true);

        var saleDto = new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        };

        await _saleService.CreateAsync(saleDto);

        _context.ChangeTracker.Clear();

        var dashboardService = new DashboardService(
            _carRepository,
            _saleRepository,
            _expenseRepository);

        var result = await dashboardService.GetDashboardAsync();

        Assert.Equal(1, result.TotalSoldCars);
        Assert.Equal(70000m, result.TotalRevenue);
        Assert.Equal(15000m, result.TotalProfit);
        Assert.Equal(0, result.InStockCars);
    }

    [Fact]
    // Databasen afviser to salg på samme bil.
    public async Task AddSale_TwiceForSameCar_DatabaseRejectsSecondSale()
    {
        var car = await CreateCarAsync();

        await _saleRepository.AddAsync(new Sale
        {
            CarId = car.Id,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        });

        _context.ChangeTracker.Clear();

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
        {
            await _saleRepository.AddAsync(new Sale
            {
                CarId = car.Id,
                SalePrice = 75000m,
                SaleDate = DateTime.Today
            });
        });
    }

    [Fact]
    // Inaktive medarbejdere må ikke tilknyttes nye salg.
    public async Task CreateSale_InactiveEmployee_DoesNotSaveSale()
    {
        var car = await CreateCarAsync();

        _identityServiceMock
            .Setup(service => service.IsActiveEmployeeAsync(EmployeeId))
            .ReturnsAsync(false);

        var saleDto = new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        };

        var result = await _saleService.CreateAsync(saleDto);

        _context.ChangeTracker.Clear();

        var savedSale = await _saleRepository.GetByCarIdAsync(car.Id);
        var savedCar = await _carRepository.GetByIdAsync(car.Id);

        Assert.Null(result);
        Assert.Null(savedSale);
        Assert.NotNull(savedCar);
        Assert.Equal(CarStatus.InStock, savedCar.Status);
    }

    [Fact]
    // Solgte biler må ikke slettes sammen med salgshistorikken.
    public async Task DeleteSoldCar_PreservesSaleHistory()
    {
        var car = await CreateCarAsync();

        var sale = await _saleService.CreateAsync(new SaleDto
        {
            CarId = car.Id,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Today
        });

        Assert.NotNull(sale);

        _context.ChangeTracker.Clear();

        var carService = new CarService(
            _carRepository,
            new FileStorageService());

        var deleted = await carService.DeleteAsync(car.Id);

        _context.ChangeTracker.Clear();

        Assert.False(deleted);
        Assert.NotNull(await _carRepository.GetByIdAsync(car.Id));
        Assert.NotNull(await _saleRepository.GetByCarIdAsync(car.Id));
    }

    private async Task<Car> CreateCarAsync(bool withExpenses = false)
    {
        var car = new Car
        {
            RegistrationNumber = "TEST123",
            Brand = "Toyota",
            Model = "Yaris",
            Year = 2020,
            PurchasePrice = 50000m,
            ListingPrice = 70000m,
            Status = CarStatus.InStock
        };

        if (withExpenses)
        {
            car.Expenses.Add(new Expense
            {
                Amount = 3000m,
                Type = "Reparation",
                Date = DateTime.Today
            });

            car.Expenses.Add(new Expense
            {
                Amount = 2000m,
                Type = "Klargøring",
                Date = DateTime.Today
            });
        }

        await _carRepository.AddAsync(car);

        return car;
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
