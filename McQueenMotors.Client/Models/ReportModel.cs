namespace McQueenMotors.Client.Models;

public class ReportModel
{
	public DateTime FromDate { get; set; }

	public DateTime ToDate { get; set; }

	public int TotalSoldCars { get; set; }

	public decimal TotalRevenue { get; set; }

	public decimal TotalCosts { get; set; }

	public decimal TotalProfit { get; set; }

	public IEnumerable<ReportSaleModel> Sales { get; set; }
		= new List<ReportSaleModel>();
}

public class ReportSaleModel
{
	public int SaleId { get; set; }

	public int CarId { get; set; }

	public string CarName { get; set; } = string.Empty;

	public string RegistrationNumber { get; set; }
		= string.Empty;

	public DateTime SaleDate { get; set; }

	public decimal SalePrice { get; set; }

	public decimal TotalCost { get; set; }

	public decimal Profit { get; set; }
}