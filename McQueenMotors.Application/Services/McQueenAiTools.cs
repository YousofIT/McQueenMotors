
using System.ComponentModel;
using System.Globalization;
using McQueenMotors.Application.Interfaces;
using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Application.Services;

// Funktioner, som AI'en kan bruge til at læse data.
public class McQueenAiTools
{
    private readonly IReportService _reportService;
    private readonly ISaleService _saleService;
    private readonly ICarService _carService;
    private readonly IAuthService _authService;

    public McQueenAiTools(
        IReportService reportService,
        ISaleService saleService,
        ICarService carService,
        IAuthService authService)
    {
        _reportService = reportService;
        _saleService = saleService;
        _carService = carService;
        _authService = authService;
    }

    [Description("Get the number of sold cars, total revenue, total cost and profit for a date range. Dates must be yyyy-MM-dd and are inclusive.")]
    public async Task<object> GetSalesSummary(
        string fromDate,
        string toDate)
    {
        if (!TryReadDates(fromDate, toDate, out var from, out var to))
        {
            return new
            {
                Error = "Angiv en gyldig periode som yyyy-MM-dd."
            };
        }

        var report = await _reportService.GetReportAsync(from, to);

        return new
        {
            FromDate = fromDate,
            ToDate = toDate,
            report.TotalSoldCars,
            report.TotalRevenue,
            report.TotalCosts,
            report.TotalProfit,
            Currency = "DKK"
        };
    }

    [Description("Rank employees by cars sold, revenue or profit in a date range. sortBy must be count, revenue or profit. Dates must be yyyy-MM-dd and are inclusive. Inactive employees are included.")]
    public async Task<object> GetEmployeeRanking(
        string fromDate,
        string toDate,
        string sortBy = "count")
    {
        if (!TryReadDates(fromDate, toDate, out var from, out var to))
        {
            return new
            {
                Error = "Angiv en gyldig periode som yyyy-MM-dd."
            };
        }

        if (sortBy != "count" &&
            sortBy != "revenue" &&
            sortBy != "profit")
        {
            return new
            {
                Error = "sortBy skal være count, revenue eller profit."
            };
        }

        var toExclusive = to.AddDays(1);

        var sales = (await _saleService.GetAllAsync())
            .Where(sale =>
                sale.SaleDate >= from &&
                sale.SaleDate < toExclusive)
            .ToList();

        var employees = await _authService.GetEmployeesAsync();

        var ranking = employees
            .Where(employee => employee.Role == "Employee")
            .Select(employee =>
            {
                var employeeSales = sales
                    .Where(sale => sale.EmployeeId == employee.Id)
                    .ToList();

                return new
                {
                    employee.Name,
                    employee.EmployeeNumber,
                    CarsSold = employeeSales.Count,
                    Revenue = employeeSales.Sum(
                        sale => sale.SalePrice),
                    TotalCost = employeeSales.Sum(
                        sale => sale.SalePrice - sale.Profit),
                    Profit = employeeSales.Sum(
                        sale => sale.Profit)
                };
            })
            .Where(employee => employee.CarsSold > 0)
            .ToList();

        var sorted = sortBy switch
        {
            "revenue" => ranking
                .OrderByDescending(employee => employee.Revenue)
                .ThenBy(employee => employee.Name),

            "profit" => ranking
                .OrderByDescending(employee => employee.Profit)
                .ThenBy(employee => employee.Name),

            _ => ranking
                .OrderByDescending(employee => employee.CarsSold)
                .ThenBy(employee => employee.Name)
        };

        return new
        {
            FromDate = fromDate,
            ToDate = toDate,
            SortedBy = sortBy,
            Employees = sorted.Take(10).ToList(),
            SalesWithoutEmployee = sales.Count(
                sale => sale.EmployeeId == null),
            Currency = "DKK"
        };
    }

    [Description("Get current inventory counts and up to 10 available cars. Optionally filter by brand, model or registration number using searchText. Sold cars are excluded.")]
    public async Task<object> GetInventory(
        string searchText = "")
    {
        var cars = (await _carService.GetAllAsync()).ToList();

        var available = cars
            .Where(car =>
                car.Status == CarStatus.InStock ||
                car.Status == CarStatus.InPreparation)
            .ToList();

        var filtered = string.IsNullOrWhiteSpace(searchText)
            ? available
            : available.Where(car =>
                car.Brand.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) ||
                car.Model.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) ||
                car.RegistrationNumber.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

        return new
        {
            InStockCount = cars.Count(
                car => car.Status == CarStatus.InStock),

            InPreparationCount = cars.Count(
                car => car.Status == CarStatus.InPreparation),

            MatchingAvailableCars = filtered.Count,

            Cars = filtered.Take(10).Select(car => new
            {
                car.RegistrationNumber,
                car.Brand,
                car.Model,
                car.Year,
                Status = car.Status.ToString(),
                car.ListingPrice
            }).ToList(),

            Currency = "DKK"
        };
    }

    [Description("Get up to 10 sold cars with the highest profit or revenue in a date range. sortBy must be profit or revenue. Dates must be yyyy-MM-dd and are inclusive.")]
    public async Task<object> GetTopSales(
        string fromDate,
        string toDate,
        string sortBy = "profit")
    {
        if (!TryReadDates(fromDate, toDate, out var from, out var to))
        {
            return new
            {
                Error = "Angiv en gyldig periode som yyyy-MM-dd."
            };
        }

        if (sortBy != "profit" && sortBy != "revenue")
        {
            return new
            {
                Error = "sortBy skal være profit eller revenue."
            };
        }

        var report = await _reportService.GetReportAsync(from, to);

        var sorted = sortBy == "revenue"
            ? report.Sales.OrderByDescending(
                sale => sale.SalePrice)
            : report.Sales.OrderByDescending(
                sale => sale.Profit);

        return new
        {
            FromDate = fromDate,
            ToDate = toDate,
            SortedBy = sortBy,
            TotalMatches = report.Sales.Count(),

            Sales = sorted.Take(10).Select(sale => new
            {
                sale.CarName,
                sale.RegistrationNumber,
                sale.SaleDate,
                sale.SalePrice,
                sale.TotalCost,
                sale.Profit
            }).ToList(),

            Currency = "DKK"
        };
    }

    // NY FUNKTION:
    // Hent salg og økonomi for én bestemt medarbejder.
    [Description("Get actual sales, revenue, costs and profit for one named employee in a specific date range. Dates must be yyyy-MM-dd and are inclusive.")]
    public async Task<object> GetEmployeeSales(
        string employeeName,
        string fromDate,
        string toDate)
    {
        if (string.IsNullOrWhiteSpace(employeeName) ||
            employeeName.Length > 100)
        {
            return new
            {
                Error = "Angiv et gyldigt medarbejdernavn."
            };
        }

        if (!TryReadDates(fromDate, toDate, out var from, out var to))
        {
            return new
            {
                Error = "Angiv en gyldig periode som yyyy-MM-dd."
            };
        }

        var name = employeeName.Trim();
        var employees = (await _authService.GetEmployeesAsync())
            .ToList();

        // Find først et præcist navnematch.
        var matches = employees
            .Where(employee =>
                string.Equals(
                    employee.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Hvis der ikke er et præcist match,
        // tillader vi et entydigt delvist match.
        if (matches.Count == 0)
        {
            matches = employees
                .Where(employee =>
                    employee.Name.Contains(
                        name,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (matches.Count == 0)
        {
            return new
            {
                Error = $"Medarbejderen '{name}' blev ikke fundet."
            };
        }

        // Vi må ikke gætte, hvis flere medarbejdere
        // passer på det samme navn.
        if (matches.Count > 1)
        {
            return new
            {
                Error = $"Flere medarbejdere matcher '{name}'. " +
                        "Angiv et mere præcist navn."
            };
        }

        var employeeMatch = matches[0];
        var toExclusive = to.AddDays(1);

        var sales = (await _saleService.GetAllAsync())
            .Where(sale =>
                sale.EmployeeId == employeeMatch.Id &&
                sale.SaleDate >= from &&
                sale.SaleDate < toExclusive)
            .ToList();

        return new
        {
            Employee = employeeMatch.Name,
            employeeMatch.EmployeeNumber,
            FromDate = fromDate,
            ToDate = toDate,
            CarsSold = sales.Count,
            Revenue = sales.Sum(sale => sale.SalePrice),
            TotalCosts = sales.Sum(
                sale => sale.SalePrice - sale.Profit),
            Profit = sales.Sum(sale => sale.Profit),
            Currency = "DKK"
        };
    }

    private static bool TryReadDates(
        string fromDate,
        string toDate,
        out DateTime from,
        out DateTime to)
    {
        var validFrom = DateTime.TryParseExact(
            fromDate,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out from);

        var validTo = DateTime.TryParseExact(
            toDate,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out to);

        return validFrom &&
               validTo &&
               from <= to &&
               to.Year < 9999;
    }
}
