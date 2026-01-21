using System.ComponentModel.DataAnnotations;

namespace TaxiRentalAPI.DTO.UserData
{
    public class LoginRequest
    {
        [EmailAddress]
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
