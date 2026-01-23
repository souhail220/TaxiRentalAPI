using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaxiRentalAPI.Models.BookingModels;

namespace TaxiRentalAPI.Models.CarModels
{
    public class Car
    {
        [Key]
        public long Id { get; set; }
        public long UserId { get; set; }
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; }
        public ICollection<CarRegion> CarRegions { get; set; } = new List<CarRegion>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public User User { get; set; } = null!;
        public CarModel Model { get; set; } = null!;
    }
}
