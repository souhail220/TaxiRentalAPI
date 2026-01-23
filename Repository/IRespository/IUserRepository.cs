using TaxiRentalAPI.DTO;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;

namespace TaxiRentalAPI.Repository.IRespository
{
    public interface IUserRepository
    {
        bool IsUniqueEmail(string email);
        bool IsUniqueUsername(string email);
        Task<Role?> GetRole(RoleName roleName);
        Task<LoginResponse> Login(LoginRequest loginRequest);
        Task<RegisterResponse> Register(UserCreate registrationRequest);
        Task<List<UserDTO>> GetUsers();
        Task<UserDTO?> GetUserById(long id);

        Task<UserDTO?> UpdateUserProfile(long id, UserDTO user);
    }
}
