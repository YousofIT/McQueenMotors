
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Application.Services;
using McQueenMotors.Domain.Entities;
using Moq;
using Xunit;

namespace McQueenMotors.Application.Tests.Unit.Reports;

public class ReportServiceTests
{
    // TEST 1 - Boundary Value Analysis
    // Salg på periodens første tidspunkt skal medregnes.
    [Fact]
    public async Task GetReportAsync_SaleAtStartDate_IsIncluded()
    {
        // Arrange
        var from = new DateTime(2026, 10, 1);
        var to = new DateTime(2026, 10, 31);

        var sale = CreateSale(1, 1, from);
        var car = CreateCar(1);

        var service = CreateService(
            new[] { sale },
            new[] { car });

        // Act
        var result = await service.GetReportAsync(from, to);

        // Assert
        Assert.Equal(1, result.TotalSoldCars);
        Assert.Equal(1, Assert.Single(result.Sales).SaleId);
    }

    // TEST 2 - Boundary Value Analysis
    // Salg i sidste øjeblik af slutdatoen skal medregnes.
    [Fact]
    public async Task GetReportAsync_SaleAtEndDate_IsIncluded()
    {
        // Arrange
        var from = new DateTime(2026, 10, 1);
        var to = new DateTime(2026, 10, 31);

        var lastMoment = to.AddDays(1).AddTicks(-1);

        var sale = CreateSale(1, 1, lastMoment);
        var car = CreateCar(1);

        var service = CreateService(
            new[] { sale },
            new[] { car });

        // Act
        var result = await service.GetReportAsync(from, to);

        // Assert
        Assert.Equal(1, result.TotalSoldCars);
        Assert.Equal(1, Assert.Single(result.Sales).SaleId);
    }

    // TEST 3 - Equivalence Partitioning
    // Kun salg inden for den valgte periode må medregnes.
    [Fact]
    public async Task GetReportAsync_SalesOutsidePeriod_AreExcluded()
    {
        // Arrange
        var from = new DateTime(2026, 10, 1);
        var to = new DateTime(2026, 10, 31);

        var sales = new[]
        {
            // Lige før perioden
            CreateSale(1, 1, from.AddTicks(-1)),

            // Inden for perioden
            CreateSale(2, 2, new DateTime(2026, 10, 15)),

            // Lige efter perioden
            CreateSale(3, 3, to.AddDays(1))
        };

        var cars = new[]
        {
            CreateCar(1),
            CreateCar(2),
            CreateCar(3)
        };

        var service = CreateService(sales, cars);

        // Act
        var result = await service.GetReportAsync(from, to);

        // Assert
        Assert.Equal(1, result.TotalSoldCars);
        Assert.Equal(2, Assert.Single(result.Sales).SaleId);
    }

    // TEST 4 - Risk-based Testing
    // Omsætning, omkostninger og fortjeneste skal være korrekte.
    [Fact]
    public async Task GetReportAsync_TwoSales_CalculatesCorrectTotals()
    {
        // Arrange
        var car1 = CreateCar(1, 50000m);

        car1.Expenses = new List<Expense>
        {
            new Expense { CarId = 1, Amount = 3000m },
            new Expense { CarId = 1, Amount = 2000m }
        };

        var car2 = CreateCar(2, 80000m);

        var sales = new[]
        {
            CreateSale(
                1, 1,
                new DateTime(2026, 10, 10),
                70000m, 15000m),

            CreateSale(
                2, 2,
                new DateTime(2026, 10, 20),
                90000m, 10000m)
        };

        var service = CreateService(
            sales,
            new[] { car1, car2 });

        // Act
        var result = await service.GetReportAsync(
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 31));

        // Assert
        Assert.Equal(2, result.TotalSoldCars);
        Assert.Equal(160000m, result.TotalRevenue);
        Assert.Equal(135000m, result.TotalCosts);
        Assert.Equal(25000m, result.TotalProfit);

        // Kontrollér også den første bils omkostninger.
        var firstSale = result.Sales.Single(s => s.CarId == 1);

        Assert.Equal(55000m, firstSale.TotalCost);
        Assert.Equal(15000m, firstSale.Profit);
    }

    // TEST 5 - Equivalence Partitioning
    // En periode uden salg skal have nul i alle nøgletal.
    [Fact]
    public async Task GetReportAsync_NoSales_ReturnsZeroTotals()
    {
        // Arrange
        var service = CreateService(
            Array.Empty<Sale>(),
            Array.Empty<Car>());

        // Act
        var result = await service.GetReportAsync(
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 31));

        // Assert
        Assert.Equal(0, result.TotalSoldCars);
        Assert.Equal(0m, result.TotalRevenue);
        Assert.Equal(0m, result.TotalCosts);
        Assert.Equal(0m, result.TotalProfit);
        Assert.Empty(result.Sales);
    }

    // TEST 6 - Functional Testing
    // De nyeste salg skal vises først i rapporten.
    [Fact]
    public async Task GetReportAsync_MultipleSales_SortsNewestFirst()
    {
        // Arrange
        var olderSale = CreateSale(
            1, 1, new DateTime(2026, 10, 5));

        var newerSale = CreateSale(
            2, 2, new DateTime(2026, 10, 25));

        var service = CreateService(
            new[] { olderSale, newerSale },
            new[] { CreateCar(1), CreateCar(2) });

        // Act
        var result = await service.GetReportAsync(
            new DateTime(2026, 10, 1),
            new DateTime(2026, 10, 31));

        var sales = result.Sales.ToList();

        // Assert
        Assert.Equal(2, sales.Count);
        Assert.Equal(2, sales[0].SaleId);
        Assert.Equal(1, sales[1].SaleId);
    }

    // HJÆLPEMETODER
    // Gør det nemmere at oprette testdata.

    private static ReportService CreateService(
        IEnumerable<Sale> sales,
        IEnumerable<Car> cars)
    {
        var saleRepositoryMock = new Mock<ISaleRepository>();
        var carRepositoryMock = new Mock<ICarRepository>();

        saleRepositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(sales);

        carRepositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(cars);

        return new ReportService(
            saleRepositoryMock.Object,
            carRepositoryMock.Object);
    }

    private static Car CreateCar(
        int id,
        decimal purchasePrice = 50000m)
    {
        return new Car
        {
            Id = id,
            Brand = "Toyota",
            Model = "Corolla",
            PurchasePrice = purchasePrice
        };
    }

    private static Sale CreateSale(
        int id,
        int carId,
        DateTime saleDate,
        decimal salePrice = 70000m,
        decimal profit = 20000m)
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
