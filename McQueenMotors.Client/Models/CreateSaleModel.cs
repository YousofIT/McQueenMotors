
using System.ComponentModel.DataAnnotations;

namespace McQueenMotors.Client.Models;

public class CreateSaleModel
{
    public int CarId { get; set; }

    [Required(ErrorMessage = "Vælg en medarbejder.")]
    public string? EmployeeId { get; set; }

    [Range(
        0.01,
        999999999,
        ErrorMessage = "Salgsprisen skal være større end 0.")]
    public decimal SalePrice { get; set; }

    [Required(ErrorMessage = "Salgsdato skal udfyldes.")]
    public DateTime SaleDate { get; set; } = DateTime.Today;
}
