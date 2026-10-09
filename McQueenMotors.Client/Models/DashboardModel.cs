namespace McQueenMotors.Client.Models;

public class DashboardModel
{
    public int TotalSoldCars { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalProfit { get; set; }

    public int InStockCars { get; set; }
    public int InPreparationCars { get; set; }

    public IEnumerable<MonthlySalesModel> MonthlySales { get; set; }
        = new List<MonthlySalesModel>();

    public IEnumerable<RecentSaleModel> RecentSales { get; set; }
        = new List<RecentSaleModel>();

    public IEnumerable<RecentExpenseModel> RecentExpenses { get; set; }
        = new List<RecentExpenseModel>();
}

public class MonthlySalesModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int NumberOfSales { get; set; }
}

public class RecentSaleModel
{
    public int SaleId { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public decimal Profit { get; set; }
    public DateTime SaleDate { get; set; }
}

public class RecentExpenseModel
{
    public int ExpenseId { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}