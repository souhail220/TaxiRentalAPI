namespace TaxiRentalAPI.DTO.UserData
{
    public class LoginResponse
    {
        public string? Token { get; set; }
        public UserDTO? User { get; set; }
        public string? ErrorMessage;
    }
}
