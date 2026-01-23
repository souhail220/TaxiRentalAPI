using System.ComponentModel.DataAnnotations.Schema;
using TaxiRentalAPI.Models.BookingModels;

namespace TaxiRentalAPI.Models.CarModels
{
    public class Car
    {
        public required long Id { get; set; }
        [ForeignKey("Owner")]
        public long OwnerId { get; set; }
        [ForeignKey("CarModel")]
        public int ModelId { get; set; }
        public int Year { get; set; }
        public string LicensePlate { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public User Owner { get; set; } = null!;
        public CarModel Model { get; set; } = null!;
    }
}
