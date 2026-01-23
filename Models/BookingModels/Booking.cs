using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Models.BookingModels
{
    public class Booking
    {
        public required long Id { get; set; }
        public required long CarId { get; set; }
        public required long UserId { get; set; }
        public required BookingStatus Status { get; set; }
        public required DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? TotalPrice { get; set; }
        public required DateTime CreatedAt { get; set; }
        public required Car Car { get; set; }
        public required User User { get; set; }
    }
}
