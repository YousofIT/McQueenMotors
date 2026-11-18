
namespace McQueenMotors.Application.DTOs;

public class EmployeeDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public int? EmployeeNumber { get; set; }

    public bool IsActive { get; set; } = true;

    public int SalesCount { get; set; }

    public decimal TotalRevenue { get; set; }

    public decimal TotalCost { get; set; }

    public decimal TotalProfit { get; set; }
}
