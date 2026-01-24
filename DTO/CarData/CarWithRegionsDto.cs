using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.DTO.CarData
{
    public class CarWithRegionsDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; }
        public List<Region> Regions { get; set; } = new();
    }
}
