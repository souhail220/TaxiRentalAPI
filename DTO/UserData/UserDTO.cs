using System.ComponentModel.DataAnnotations;
using TaxiRentalAPI.Models;

namespace TaxiRentalAPI.DTO.UserData
{
    public class UserDTO
    {
        public required long UserId { get; set; }

        [EmailAddress]
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required RoleName RoleName { get; set; }
        public string? phoneNumber { get; set; }
        public string? city { get; set; }
    }
}
