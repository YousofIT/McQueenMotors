
namespace McQueenMotors.Client.Models;

public class SaleModel
{
    public int Id { get; set; }

    public int CarId { get; set; }

    public string? EmployeeId { get; set; }

    public decimal SalePrice { get; set; }

    public DateTime SaleDate { get; set; }

    public decimal Profit { get; set; }
}
