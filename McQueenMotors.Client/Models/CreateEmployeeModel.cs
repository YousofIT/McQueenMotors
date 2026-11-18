
using System.ComponentModel.DataAnnotations;

namespace McQueenMotors.Client.Models;

public class CreateEmployeeModel
{
    [Required(ErrorMessage = "Navn skal udfyldes.")]
    [StringLength(
        100,
        ErrorMessage = "Navnet må højst være 100 tegn.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brugernavn skal udfyldes.")]
    [StringLength(
        50,
        MinimumLength = 3,
        ErrorMessage = "Brugernavnet skal være mellem 3 og 50 tegn.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail skal udfyldes.")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adgangskode skal udfyldes.")]
    [MinLength(
        6,
        ErrorMessage = "Adgangskoden skal være mindst 6 tegn.")]
    public string Password { get; set; } = string.Empty;
}
