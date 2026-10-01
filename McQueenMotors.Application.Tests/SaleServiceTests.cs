using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using Moq;

namespace McQueenMotors.Application.Tests;

public class SaleServiceTests
{
    private readonly Mock<ISaleRepository> _saleRepositoryMock;
    private readonly Mock<ICarRepository> _carRepositoryMock;
    private readonly SaleService _saleService;

    public SaleServiceTests()
    {
        _saleRepositoryMock = new Mock<ISaleRepository>();
        _carRepositoryMock = new Mock<ICarRepository>();

        _saleService = new SaleService(
            _saleRepositoryMock.Object,
            _carRepositoryMock.Object);
    }

    [Fact]
    // Tester at profit beregnes korrekt i SaleService.CreateAsync.
    // Salgspris - (købspris + omkostninger) = profit
    public async Task CreateAsync_ValidSale_CalculatesCorrectProfit()
    {
        // Arrange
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
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        // Act
        var result = await _saleService.CreateAsync(saleDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(15000m, result.Profit);
    }
    [Fact]
    // Tester at et salg afvises, hvis bilen ikke findes i SaleService.CreateAsync
    public async Task CreateAsync_CarDoesNotExist_ReturnsNull()
{
    // Arrange
    var saleDto = new SaleDto
    {
        CarId = 1,
        SalePrice = 70000m,
        SaleDate = DateTime.Now
    };

    _carRepositoryMock
        .Setup(repository => repository.GetByIdAsync(1))
        .ReturnsAsync((Car?)null);

    // Act
    var result = await _saleService.CreateAsync(saleDto);

    // Assert
    Assert.Null(result);
}
    [Fact]
    // Tester existingSale != null-reglen i SaleService.CreateAsync.
    public async Task CreateAsync_CarAlreadyHasSale_ReturnsNull()
    {
        // Arrange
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
            SalePrice = 75000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync(existingSale);

        // Act
        var result = await _saleService.CreateAsync(saleDto);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    // Tester car.Status == CarStatus.Sold-reglen i SaleService.CreateAsync.
    public async Task CreateAsync_CarIsAlreadySold_ReturnsNull()
    {
        // Arrange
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
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        // Act
        var result = await _saleService.CreateAsync(saleDto);

        // Assert
        Assert.Null(result);
    }
    [Fact]
    // Tester statusskiftet fra InStock til Sold i SaleService.CreateAsync.
    public async Task CreateAsync_ValidSale_ChangesCarStatusToSold()
    {
        // Arrange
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
            SalePrice = 70000m,
            SaleDate = DateTime.Now
        };

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        _saleRepositoryMock
            .Setup(repository => repository.GetByCarIdAsync(1))
            .ReturnsAsync((Sale?)null);

        // Act
        var result = await _saleService.CreateAsync(saleDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(CarStatus.Sold, car.Status);

        _carRepositoryMock.Verify(
            repository => repository.UpdateAsync(car),
            Times.Once);
    }
    [Fact]
    // Tester genberegningen af Profit i SaleService.UpdateAsync.
    public async Task UpdateAsync_ChangedSalePrice_RecalculatesProfit()
    {
        // Arrange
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
            SalePrice = 70000m,
            Profit = 15000m
        };

        var updatedSaleDto = new SaleDto
        {
            CarId = 1,
            SalePrice = 80000m,
            SaleDate = DateTime.Now
        };

        _saleRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(existingSale);

        _carRepositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(car);

        // Act
        var result = await _saleService.UpdateAsync(1, updatedSaleDto);

        // Assert
        Assert.True(result);
        Assert.Equal(25000m, existingSale.Profit);

        _saleRepositoryMock.Verify(
            repository => repository.UpdateAsync(existingSale),
            Times.Once);
    }

}