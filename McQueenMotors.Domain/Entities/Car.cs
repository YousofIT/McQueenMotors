using McQueenMotors.Domain.Enums;

namespace McQueenMotors.Domain.Entities
{
    public class Car
    {
        public int Id { get; set; }

        public string RegistrationNumber { get; set; } = string.Empty;

        public string? Vin { get; set; }

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Mileage { get; set; }

        public FuelType FuelType { get; set; }

        public TransmissionType Transmission { get; set; }

        public string Color { get; set; } = string.Empty;

        public int? NumberOfDoors { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal ListingPrice { get; set; }

        public CarStatus Status { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public ICollection<Expense> Expenses { get; set; }
            = new List<Expense>();

        public Sale? Sale { get; set; }
    }
}