namespace TaxiRentalAPI.Models.CarModels
{
    public class Region
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public ICollection<CarRegion> CarRegions { get; set; } = new List<CarRegion>();
    }
}
