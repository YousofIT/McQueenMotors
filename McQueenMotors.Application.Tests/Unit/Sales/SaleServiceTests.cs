
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests;

public class SaleServiceTests
{
    private readonly Mock<ISaleRepository> _saleRepositoryMock;
    private readonly Mock<ICarRepository> _carRepositoryMock;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly SaleService _saleService;

    private const string EmployeeId = "employee-1";

    public SaleServiceTests()
    {
        _saleRepositoryMock = new Mock<ISaleRepository>();
        _carRepositoryMock = new Mock<ICarRepository>();
        _identityServiceMock = new Mock<IIdentityService>();

        _identityServiceMock
            .Setup(service => service.IsActiveEmployeeAsync(EmployeeId))
            .ReturnsAsync(true);

        _saleService = new SaleService(
            _saleRepositoryMock.Object,
            _carRepositoryMock.Object,
            _identityServiceMock.Object);
    }

    // TEST 1 - Korrekt fortjeneste
    [Fact]
    public async Task CreateAsync_ValidSale_CalculatesCorrectProfit()
    {
        var car = new Car
        {
            Id = 1,
            PurchasePrice = 50000m,
            Status = CarStatus.InStock,
            Expenses = new List<Expense>
            {
                new Expense { Amount = 3000m },
                new Expense { Amount = 2000m }
            }
        };

        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        var result = await _saleService.CreateAsync(saleDto);

        Assert.NotNull(result);
        Assert.Equal(15000m, result.Profit);
        Assert.Equal(EmployeeId, result.EmployeeId);

        _saleRepositoryMock.Verify(
            repository => repository.AddAsync(
                It.Is<Sale>(sale =>
                    sale.EmployeeId == EmployeeId &&
                    sale.Profit == 15000m)),
            Times.Once);
    }

    // TEST 2 - Bilen findes ikke
    [Fact]
    public async Task CreateAsync_CarDoesNotExist_ReturnsNull()
    {
        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        var result = await _saleService.CreateAsync(saleDto);

        Assert.Null(result);
    }

    // TEST 3 - Bilen har allerede et salg
    [Fact]
    public async Task CreateAsync_CarAlreadyHasSale_ReturnsNull()
    {
        var car = new Car
        {
            Id = 1,
            PurchasePrice = 50000m,
            Status = CarStatus.InStock,
            Expenses = new List<Expense>()
        };

        var existingSale = new Sale
        {
            Id = 1,
            CarId = 1,
            SalePrice = 70000m
        };

        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 75000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync(existingSale);

        var result = await _saleService.CreateAsync(saleDto);

        Assert.Null(result);
    }

    // TEST 4 - Bilen er allerede solgt
    [Fact]
    public async Task CreateAsync_CarIsAlreadySold_ReturnsNull()
    {
        var car = new Car
        {
            Id = 1,
            PurchasePrice = 50000m,
            Status = CarStatus.Sold,
            Expenses = new List<Expense>()
        };

        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        var result = await _saleService.CreateAsync(saleDto);

        Assert.Null(result);
    }

    // TEST 5 - Bilens status ændres til Sold
    [Fact]
    public async Task CreateAsync_ValidSale_ChangesCarStatusToSold()
    {
        var car = new Car
        {
            Id = 1,
            PurchasePrice = 50000m,
            Status = CarStatus.InStock,
            Expenses = new List<Expense>()
        };

        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        var result = await _saleService.CreateAsync(saleDto);

        Assert.NotNull(result);
        Assert.Equal(CarStatus.Sold, car.Status);

        _saleRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Sale>()),
            Times.Once);

        _carRepositoryMock.Verify(
            repository => repository.UpdateAsync(car),
            Times.Never);
    }

    // TEST 6 - Genberegning af fortjeneste
    [Fact]
    public async Task UpdateAsync_ChangedSalePrice_RecalculatesProfit()
    {
        var car = new Car
        {
            Id = 1,
            PurchasePrice = 50000m,
            Expenses = new List<Expense>
            {
                new Expense { Amount = 3000m },
                new Expense { Amount = 2000m }
            }
        };

        var existingSale = new Sale
        {
            Id = 1,
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            Profit = 15000m
        };

        var updatedSaleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = "another-employee",
            SalePrice = 80000m,
            SaleDate = DateTime.Now
        };

        _saleRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(existingSale);

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        var result = await _saleService.UpdateAsync(
            1,
            updatedSaleDto);

        Assert.True(result);
        Assert.Equal(25000m, existingSale.Profit);
        Assert.Equal(EmployeeId, existingSale.EmployeeId);

        _saleRepositoryMock.Verify(
            repository => repository.UpdateAsync(existingSale),
            Times.Once);
    }

    // TEST 7 - Inaktiv medarbejder afvises
    [Fact]
    public async Task CreateAsync_InactiveEmployee_ReturnsNull()
    {
        _identityServiceMock
            .Setup(service => service.IsActiveEmployeeAsync(EmployeeId))
            .ReturnsAsync(false);

        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        var result = await _saleService.CreateAsync(saleDto);

        Assert.Null(result);

        _saleRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Sale>()),
            Times.Never);
    }

    // TEST 8 - Medarbejder skal vælges
    [Fact]
    public async Task CreateAsync_NoEmployeeSelected_ReturnsNull()
    {
        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = null,
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        var result = await _saleService.CreateAsync(saleDto);

        Assert.Null(result);

        _saleRepositoryMock.Verify(
            repository => repository.AddAsync(It.IsAny<Sale>()),
            Times.Never);
    }

    // TEST 9 - NY - Branch Testing
    // Et salg, som ikke findes, må ikke opdateres.
    [Fact]
    public async Task UpdateAsync_SaleDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var saleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 80000m,
            SaleDate = new DateTime(2026, 11, 17)
        };

        _saleRepositoryMock
            .Setup(repository => repository.GetByIdAsync(999))
            .ReturnsAsync((Sale?)null);

        // Act
        var result = await _saleService.UpdateAsync(999, saleDto);

        // Assert
        Assert.False(result);

        _carRepositoryMock.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>()),
            Times.Never);

        _saleRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Sale>()),
            Times.Never);
    }

    // TEST 10 - NY - Branch Testing
    // Et salg må ikke opdateres, hvis bilen mangler.
    [Fact]
    public async Task UpdateAsync_CarDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var existingSale = new Sale
        {
            Id = 1,
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 70000m,
            Profit = 15000m
        };

        var updatedSaleDto = new SaleDto
        {
            CarId = 1,
            EmployeeId = EmployeeId,
            SalePrice = 80000m,
            SaleDate = new DateTime(2026, 11, 17)
        };

        _saleRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(existingSale);

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        // Act
        var result = await _saleService.UpdateAsync(
            1,
            updatedSaleDto);

        // Assert
        Assert.False(result);

        // Det eksisterende salg må ikke være ændret.
        Assert.Equal(70000m, existingSale.SalePrice);
        Assert.Equal(15000m, existingSale.Profit);

        _saleRepositoryMock.Verify(
            repository => repository.UpdateAsync(It.IsAny<Sale>()),
            Times.Never);
    }
}
