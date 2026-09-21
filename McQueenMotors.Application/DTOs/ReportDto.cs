using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McQueenMotors.Application.DTOs;

public class ReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public int TotalSoldCars { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCosts { get; set; }
    public decimal TotalProfit { get; set; }

    public IEnumerable<ReportSaleDto> Sales { get; set; }
        = new List<ReportSaleDto>();
}

public class ReportSaleDto
{
    public int SaleId { get; set; }
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }
    public decimal SalePrice { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Profit { get; set; }
}