using System.ComponentModel.DataAnnotations;

namespace McQueenMotors.Client.Models;

public class CreateExpenseModel
{
    public int CarId { get; set; }

    [Range(
        0.01,
        999999999,
        ErrorMessage = "Beløbet skal være større end 0.")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Type skal udfyldes.")]
    [StringLength(
        100,
        ErrorMessage = "Typen må højst være 100 tegn.")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dato skal udfyldes.")]
    public DateTime Date { get; set; } = DateTime.Today;

    [StringLength(
        100,
        ErrorMessage = "Leverandøren må højst være 100 tegn.")]
    public string? Supplier { get; set; }

    [StringLength(
        1000,
        ErrorMessage = "Beskrivelsen må højst være 1000 tegn.")]
    public string? Description { get; set; }
}