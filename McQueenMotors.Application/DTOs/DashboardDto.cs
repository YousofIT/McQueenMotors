using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McQueenMotors.Application.DTOs;

public class DashboardDto
{
    public int TotalSoldCars { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalProfit { get; set; }

    public int InStockCars { get; set; }
    public int InPreparationCars { get; set; }

    public IEnumerable<MonthlySalesDto> MonthlySales { get; set; }
        = new List<MonthlySalesDto>();

    public IEnumerable<RecentSaleDto> RecentSales { get; set; }
        = new List<RecentSaleDto>();

    public IEnumerable<RecentExpenseDto> RecentExpenses { get; set; }
        = new List<RecentExpenseDto>();
}

public class MonthlySalesDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int NumberOfSales { get; set; }
}

public class RecentSaleDto
{
    public int SaleId { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public decimal Profit { get; set; }
    public DateTime SaleDate { get; set; }
}

public class RecentExpenseDto
{
    public int ExpenseId { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}