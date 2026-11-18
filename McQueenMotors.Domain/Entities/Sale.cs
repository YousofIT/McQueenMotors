
namespace McQueenMotors.Domain.Entities
{
    public class Sale
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        // Medarbejderen, der har gennemført salget.
        // Null tillades for eksisterende salg.
        public string? EmployeeId { get; set; }

        public decimal SalePrice { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal Profit { get; set; }

        public Car Car { get; set; } = null!;
    }
}
