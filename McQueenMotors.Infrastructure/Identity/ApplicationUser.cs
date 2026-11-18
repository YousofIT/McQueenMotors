
using Microsoft.AspNetCore.Identity;

namespace McQueenMotors.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    // Unikt medarbejdernummer.
    public int? EmployeeNumber { get; set; }

    // Medarbejderen kan deaktiveres uden at blive slettet.
    public bool IsActive { get; set; } = true;

    // True efter at administratoren har nulstillet adgangskoden.
    public bool MustChangePassword { get; set; } = false;
}
