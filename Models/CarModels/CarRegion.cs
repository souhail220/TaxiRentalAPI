namespace TaxiRentalAPI.Models.CarModels
{
    public class CarRegion
    {
        public long CarId { get; set; }
        public long RegionId { get; set; }
        public Car Car { get; set; } = null!;
        public Region Region { get; set; } = null!;
    }
}
