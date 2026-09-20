using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McQueenMotors.Application.DTOs;

public class ExpenseDto
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Supplier { get; set; }
    public string? Description { get; set; }
}