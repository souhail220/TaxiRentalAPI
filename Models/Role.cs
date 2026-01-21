using TaxiRentalAPI.DTO;

namespace TaxiRentalAPI.Models
{
    public class Role
    {
        public required long RoleId { get; set; }
        public required RoleName RoleName { get; set; }
    }
}
