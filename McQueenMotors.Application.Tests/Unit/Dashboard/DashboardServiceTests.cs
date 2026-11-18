
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using McQueenMotors.Domain.Enums;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.Dashboard;

public class DashboardServiceTests
{
    // TEST 1 - Risk-based Testing
    // Kontrollerer de vigtigste økonomiske nøgletal og bilstatusser.
    [Fact]
    public async Task GetDashboardAsync_MultipleCarsAndSales_CalculatesCorrectTotals()
    {
        // Arrange
        var cars = new[]
        {
            CreateCar(1, CarStatus.InStock),
            CreateCar(2, CarStatus.InStock),
            CreateCar(3, CarStatus.InPreparation),
            CreateCar(4, CarStatus.Sold),
            CreateCar(5, CarStatus.Sold)
        };

        var sales = new[]
        {
            CreateSale(1, 4, new DateTime(2026, 10, 10),
                70000m, 15000m),

            CreateSale(2, 5, new DateTime(2026, 10, 20),
                90000m, 10000m)
        };

        var service = CreateService(cars, sales);

        // Act
        var result = await service.GetDashboardAsync();

        // Assert
        Assert.Equal(2, result.TotalSoldCars);
        Assert.Equal(160000m, result.TotalRevenue);
        Assert.Equal(25000m, result.TotalProfit);
        Assert.Equal(2, result.InStockCars);
        Assert.Equal(1, result.InPreparationCars);
    }

    // TEST 2 - Equivalence Partitioning
    // Når der findes flere end fem salg, vises kun de fem nyeste.
    [Fact]
    public async Task GetDashboardAsync_SixSales_ReturnsFiveNewest()
    {
        // Arrange
        var cars = Enumerable.Range(1, 6)
            .Select(id => CreateCar(id, CarStatus.Sold))
            .ToArray();

        var sales = Enumerable.Range(1, 6)
            .Select(id => CreateSale(
                id,
                id,
                new DateTime(2026, 10, id),
                70000m,
                15000m))
            .ToArray();

        var service = CreateService(cars, sales);

        // Act
        var result = await service.GetDashboardAsync();
        var recentSales = result.RecentSales.ToList();

        // Assert
        Assert.Equal(5, recentSales.Count);

        Assert.Equal(
            new[] { 6, 5, 4, 3, 2 },
            recentSales.Select(sale => sale.SaleId).ToArray());

        Assert.Equal("Toyota Yaris", recentSales[0].CarName);
    }

    // TEST 3 - Equivalence Partitioning
    // Salg skal tælles i den rigtige måned inden for de seneste seks måneder.
    [Fact]
    public async Task GetDashboardAsync_SalesInDifferentMonths_CountsCorrectly()
    {
        // Arrange
        var thisMonth = new DateTime(
            DateTime.Today.Year,
            DateTime.Today.Month,
            1);

        var previousMonth = thisMonth.AddMonths(-1);
        var sevenMonthsAgo = thisMonth.AddMonths(-7);

        var cars = Enumerable.Range(1, 4)
            .Select(id => CreateCar(id, CarStatus.Sold))
            .ToArray();

        var sales = new[]
        {
            CreateSale(1, 1, thisMonth, 70000m, 15000m),

            CreateSale(2, 2, previousMonth, 70000m, 15000m),

            CreateSale(3, 3, previousMonth.AddDays(5),
                70000m, 15000m),

            CreateSale(4, 4, sevenMonthsAgo,
                70000m, 15000m)
        };

        var service = CreateService(cars, sales);

        // Act
        var result = await service.GetDashboardAsync();
        var months = result.MonthlySales.ToList();

        // Assert
        Assert.Equal(6, months.Count);

        Assert.Equal(1, months.Single(month =>
            month.Year == thisMonth.Year &&
            month.Month == thisMonth.Month).NumberOfSales);

        Assert.Equal(2, months.Single(month =>
            month.Year == previousMonth.Year &&
            month.Month == previousMonth.Month).NumberOfSales);

        Assert.DoesNotContain(months, month =>
            month.Year == sevenMonthsAgo.Year &&
            month.Month == sevenMonthsAgo.Month);
    }

    // HJÆLPEMETODER
    // Vi bruger Moq i stedet for en rigtig database.

    private static DashboardService CreateService(
        IEnumerable<Car> cars,
        IEnumerable<Sale> sales)
    {
        var carRepository = new Mock<ICarRepository>();
        var saleRepository = new Mock<ISaleRepository>();
        var expenseRepository = new Mock<IExpenseRepository>();

        carRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(cars);

        saleRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(sales);

        expenseRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(Array.Empty<Expense>());

        return new DashboardService(
            carRepository.Object,
            saleRepository.Object,
            expenseRepository.Object);
    }

    private static Car CreateCar(int id, CarStatus status)
    {
        return new Car
        {
            Id = id,
            Brand = "Toyota",
            Model = "Yaris",
            Status = status
        };
    }

    private static Sale CreateSale(
        int id,
        int carId,
        DateTime saleDate,
        decimal salePrice,
        decimal profit)
    {
        return new Sale
        {
            Id = id,
            CarId = carId,
            SaleDate = saleDate,
            SalePrice = salePrice,
            Profit = profit
        };
    }
}
