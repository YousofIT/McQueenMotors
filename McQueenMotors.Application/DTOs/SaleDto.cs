using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McQueenMotors.Application.DTOs;

public class SaleDto
{
    public int Id { get; set; }
    public int CarId { get; set; }
    public decimal SalePrice { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Profit { get; set; }
}
