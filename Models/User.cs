using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Models
{
    public class User
    {
        public required long UserId { get; set; }

        [EmailAddress]
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required Role UserRole { get; set; }
        public ICollection<Car> OwnedCars { get; set; } = new List<Car>();

        [AllowNull]
        public string? phoneNumber { get; set; } = null!;
        [AllowNull]
        public string? city { get; set; }
        public bool IsVerified { get; set; } = false;

    }
}
