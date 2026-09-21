using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly ICarRepository _carRepository;
    private readonly ISaleRepository _saleRepository;
    private readonly IExpenseRepository _expenseRepository;

    public DashboardService(
        ICarRepository carRepository,
        ISaleRepository saleRepository,
        IExpenseRepository expenseRepository)
    {
        _carRepository = carRepository;
        _saleRepository = saleRepository;
        _expenseRepository = expenseRepository;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var cars = (await _carRepository.GetAllAsync()).ToList();
        var sales = (await _saleRepository.GetAllAsync()).ToList();
        var expenses = (await _expenseRepository.GetAllAsync()).ToList();

        var carNames = cars.ToDictionary(
            car => car.Id,
            car => $"{car.Brand} {car.Model}");

        var dashboard = new DashboardDto
        {
            TotalSoldCars = sales.Count,
            TotalRevenue = sales.Sum(sale => sale.SalePrice),
            TotalProfit = sales.Sum(sale => sale.Profit),

            InStockCars = cars.Count(car => car.Status == CarStatus.InStock),
            InPreparationCars = cars.Count(
                car => car.Status == CarStatus.InPreparation),

            MonthlySales = GetMonthlySales(sales),

            RecentSales = sales
                .OrderByDescending(sale => sale.SaleDate)
                .Take(5)
                .Select(sale => new RecentSaleDto
                {
                    SaleId = sale.Id,
                    CarId = sale.CarId,
                    CarName = carNames.GetValueOrDefault(
                        sale.CarId,
                        "Ukendt bil"),
                    SalePrice = sale.SalePrice,
                    Profit = sale.Profit,
                    SaleDate = sale.SaleDate
                })
                .ToList(),

            RecentExpenses = expenses
                .OrderByDescending(expense => expense.Date)
                .Take(5)
                .Select(expense => new RecentExpenseDto
                {
                    ExpenseId = expense.Id,
                    CarId = expense.CarId,
                    CarName = carNames.GetValueOrDefault(
                        expense.CarId,
                        "Ukendt bil"),
                    Type = expense.Type,
                    Amount = expense.Amount,
                    Date = expense.Date
                })
                .ToList()
        };

        return dashboard;
    }

    private static IEnumerable<MonthlySalesDto> GetMonthlySales(
        IEnumerable<Domain.Entities.Sale> sales)
    {
        var today = DateTime.Today;

        var months = Enumerable.Range(0, 6)
            .Select(offset => new DateTime(
                today.Year,
                today.Month,
                1).AddMonths(-offset))
            .OrderBy(date => date)
            .ToList();

        return months.Select(month => new MonthlySalesDto
        {
            Year = month.Year,
            Month = month.Month,
            NumberOfSales = sales.Count(sale =>
                sale.SaleDate.Year == month.Year &&
                sale.SaleDate.Month == month.Month)
        }).ToList();
    }
}