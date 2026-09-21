using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;

namespace McQueenMotors.Application.Services;

public class ReportService : IReportService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICarRepository _carRepository;

    public ReportService(
        ISaleRepository saleRepository,
        ICarRepository carRepository)
    {
        _saleRepository = saleRepository;
        _carRepository = carRepository;
    }

    public async Task<ReportDto> GetReportAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var from = fromDate.Date;
        var toExclusive = toDate.Date.AddDays(1);

        var sales = (await _saleRepository.GetAllAsync())
            .Where(sale =>
                sale.SaleDate >= from &&
                sale.SaleDate < toExclusive)
            .OrderByDescending(sale => sale.SaleDate)
            .ToList();

        var cars = (await _carRepository.GetAllAsync())
            .ToDictionary(car => car.Id);

        var reportSales = sales
            .Where(sale => cars.ContainsKey(sale.CarId))
            .Select(sale =>
            {
                var car = cars[sale.CarId];

                var totalExpenses = car.Expenses
                    .Sum(expense => expense.Amount);

                var totalCost = car.PurchasePrice + totalExpenses;

                return new ReportSaleDto
                {
                    SaleId = sale.Id,
                    CarId = sale.CarId,
                    CarName = $"{car.Brand} {car.Model}",
                    RegistrationNumber = car.RegistrationNumber,
                    SaleDate = sale.SaleDate,
                    SalePrice = sale.SalePrice,
                    TotalCost = totalCost,
                    Profit = sale.Profit
                };
            })
            .ToList();

        return new ReportDto
        {
            FromDate = from,
            ToDate = toDate.Date,

            TotalSoldCars = reportSales.Count,
            TotalRevenue = reportSales.Sum(sale => sale.SalePrice),
            TotalCosts = reportSales.Sum(sale => sale.TotalCost),
            TotalProfit = reportSales.Sum(sale => sale.Profit),

            Sales = reportSales
        };
    }
}