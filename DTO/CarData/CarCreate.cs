namespace TaxiRentalAPI.DTO.CarData
{
    public class CarCreate
    {
        public long UserId { get; set; }
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; }
        public ICollection<long> regionIds { get; set; } = new List<long>();
    }
}
