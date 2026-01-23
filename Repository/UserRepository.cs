using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaxiRentalAPI.DataContext;
using TaxiRentalAPI.DTO;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;
using TaxiRentalAPI.Repository.IRespository;

namespace TaxiRentalAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DBContext context;
        private readonly IMapper mapper;
        private string? secretKey;

        public UserRepository(DBContext context, IMapper mapper, IConfiguration configuration)
        {
            this.context = context;
            this.mapper = mapper;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
        }

        private string? ValidateUser(UserCreate user)
        {
            if (user == null)
                return "User object is null.";

            if (string.IsNullOrWhiteSpace(user.Email))
                return "Email is required.";
            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(user.Email))
                return "Email format is invalid.";
            if (context.Users.Any(u => u.Email == user.Email))
                return "Email already exists.";

            if (string.IsNullOrWhiteSpace(user.Username))
                return "Username is required.";
            if (context.Users.Any(u => u.Username == user.Username))
                return "Username already exists.";

            if (string.IsNullOrWhiteSpace(user.Password))
                return "Password is required.";
            if (user.Password.Length < 8)
                return "Password must be at least 8 characters long.";

            return null;
        }

        public bool IsUniqueEmail(string email)
        {
            User? user = context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return true;
            return false;
        }
        public bool IsUniqueUsername(string username)
        {
            User? user = context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return true;
            return false;
        }

        public async Task<Role?> GetRole(RoleName roleName)
        {
            return await context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
        }

        public async Task<LoginResponse> Login(LoginRequest loginRequest)
        {
            User? user = await context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => 
                    u.Email == loginRequest.Email
                );

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
            {
                return new LoginResponse()
                {
                    ErrorMessage = "Email or Password is Incorrect."
                };
            }

            if (secretKey == null)
            {
                throw new Exception("JWT Secret key is not configured.");
            }

            // if user was found generate JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, user.UserId.ToString()),
                    new Claim(ClaimTypes.Role, user.UserRole.RoleName.ToString()),
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var TokenHandler = tokenHandler.CreateToken(tokenDescriptor);

            return new LoginResponse()
            {
                Token = tokenHandler.WriteToken(TokenHandler),
                User = mapper.Map<UserDTO>(user)
            };

        }

        public async Task<RegisterResponse> Register(UserCreate registrationRequest)
        {
            string? validationResult = ValidateUser(registrationRequest);
            if (validationResult != null)
            {
                return new RegisterResponse()
                {
                    IsSuccefull = false,
                    User = null,
                    Message = validationResult
                };
            }

            // Assign Role
            Role? role = await GetRole(registrationRequest.RoleName);
            if (role == null)
            {
                return new RegisterResponse()
                {
                    IsSuccefull = false,
                    User = null,
                    Message = "Invalid role specified."
                };
            }

            registrationRequest.UserRole = role;

            // Hash the password
            registrationRequest.Password = BCrypt.Net.BCrypt.HashPassword(registrationRequest.Password);

            // Map UserCreate to User
            User userEntity = mapper.Map<User>(registrationRequest);

            await context.Users.AddAsync(userEntity);
            await context.SaveChangesAsync();

            return new RegisterResponse()
            {
                IsSuccefull = true,
                User = mapper.Map<UserDTO>(userEntity),
                Message = "User registered successfully."
            };
        }

        public async Task<List<UserDTO>> GetUsers()
        {
            List<User> users = await context.Users
                .Include(u => u.UserRole)
                .ToListAsync();

            List<UserDTO> usersDTO = mapper.Map<List<UserDTO>>(users);

            return usersDTO;
        }

        public async Task<UserDTO?> GetUserById(long id)
        {
            var user = await context.Users.FindAsync(id);

            UserDTO userDTO = mapper.Map<UserDTO>(user);
            
            return userDTO;
        }

        public async Task<UserDTO?> UpdateUserProfile(long id, UserDTO userDTO)
        {
            User? user = await context.Users
                .FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
                return null;

            // Update only the allowed properties
            user.Email = userDTO.Email;
            user.Username = userDTO.Username;
            user.phoneNumber = userDTO.phoneNumber;
            user.city = userDTO.city;

            if (!user.IsVerified)
            {
                user.IsVerified = true;
            }
            context.Users.Update(user);
            await context.SaveChangesAsync();
            return mapper.Map<UserDTO>(userDTO);
        }
    }
}
