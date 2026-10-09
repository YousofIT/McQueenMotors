using System.ComponentModel.DataAnnotations;
using McQueenMotors.Client.Enums;

namespace McQueenMotors.Client.Models;

public class UpdateCarModel
{
    [Required(ErrorMessage = "Nummerplade skal udfyldes.")]
    [StringLength(
        20,
        ErrorMessage = "Nummerpladen må højst være 20 tegn.")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [StringLength(
        50,
        ErrorMessage = "Stelnummeret må højst være 50 tegn.")]
    public string? Vin { get; set; }

    [Required(ErrorMessage = "Mærke skal udfyldes.")]
    [StringLength(
        50,
        ErrorMessage = "Mærket må højst være 50 tegn.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model skal udfyldes.")]
    [StringLength(
        50,
        ErrorMessage = "Modellen må højst være 50 tegn.")]
    public string Model { get; set; } = string.Empty;

    [Range(
        1900,
        2100,
        ErrorMessage = "Indtast en gyldig årgang.")]
    public int Year { get; set; }

    [Range(
        0,
        int.MaxValue,
        ErrorMessage = "Kilometerstand kan ikke være negativ.")]
    public int Mileage { get; set; }

    public FuelType FuelType { get; set; }

    public TransmissionType Transmission { get; set; }

    [Required(ErrorMessage = "Farve skal udfyldes.")]
    [StringLength(
        50,
        ErrorMessage = "Farven må højst være 50 tegn.")]
    public string Color { get; set; } = string.Empty;

    [Range(
        1,
        10,
        ErrorMessage = "Antal døre skal være mellem 1 og 10.")]
    public int? NumberOfDoors { get; set; }

    [Range(
        typeof(decimal),
        "0",
        "999999999",
        ErrorMessage = "Købsprisen kan ikke være negativ.")]
    public decimal PurchasePrice { get; set; }

    [Range(
        typeof(decimal),
        "0",
        "999999999",
        ErrorMessage = "Salgsprisen kan ikke være negativ.")]
    public decimal ListingPrice { get; set; }

    public CarStatus Status { get; set; }

    [StringLength(
        1000,
        ErrorMessage = "Beskrivelsen må højst være 1000 tegn.")]
    public string? Description { get; set; }
}