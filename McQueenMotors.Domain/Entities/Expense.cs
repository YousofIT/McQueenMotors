namespace McQueenMotors.Domain.Entities
{
    public class Expense
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public decimal Amount { get; set; }

        public string Type { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string? Supplier { get; set; }

        public string? Description { get; set; }

        public Car Car { get; set; } = null!;
    }
}