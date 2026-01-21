namespace TaxiRentalAPI.Models.CarModels
{
    public class Car
    {
        public required long Id { get; set; }
        public User Owner { get; set; } = null!;

        public int ModelId { get; set; }
        public CarModel Model { get; set; } = null!;

        public int Year { get; set; }
        public string LicensePlate { get; set; } = null!;
        public decimal PricePerDay { get; set; }

        public bool IsActive { get; set; }
    }
}
