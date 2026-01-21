namespace TaxiRentalAPI.DTO.UserData
{
    public class RegisterResponse
    {
        public required string Message { get; set; }
        public required bool IsSuccefull { get; set; }
        public UserDTO? User { get; set; }
    }
}
