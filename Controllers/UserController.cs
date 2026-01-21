using Microsoft.AspNetCore.Mvc;
using TaxiRentalAPI.DataContext;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;
using Microsoft.EntityFrameworkCore;
using TaxiRentalAPI.Repository.IRespository;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;

namespace TaxiRentalAPI.Controllers
{
    [Route("api/v{version:apiVersion}/UserAuth")]
    [ApiVersion("1.0")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly APIContext context;
        private readonly IUserRepository userRepository;
        private APIResponse _APIResponse;

        public UserController(APIContext context, IUserRepository userRepository)
        {
            this.context = context;
            this.userRepository = userRepository;
            _APIResponse = new();
        }

        // CRUD

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Login([FromBody] LoginRequest userLogin)
        {
            LoginResponse loginResponse = userRepository.Login(userLogin).Result;
            if(loginResponse.User == null ||
                string.IsNullOrEmpty(loginResponse.Token))
            {
                _APIResponse.ErrorMessage.Add(loginResponse.ErrorMessage);
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                return BadRequest(_APIResponse);
            }

            _APIResponse.Result = loginResponse;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateUser([FromBody] UserCreate user)
        {
            RegisterResponse response = await userRepository.Register(user);
            if(!response.IsSuccefull)
            {
                _APIResponse.ErrorMessage.Add(response.Message);
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                return BadRequest(_APIResponse);
            }

            _APIResponse.Result = response;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.Created;
            return Ok(_APIResponse);
        }

        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetUsers()
        {
            List<User> users = context.Users
                .Include(u => u.UserRole)
                .ToList();

            if (users.Count == 0)
                return NotFound("No users found.");
            return Ok(users);
        }

        [HttpGet("users/{id}")]
        [Authorize]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        public IActionResult GetUser(long id)
        {
            var user = context.Users.Find(id);
            if (user == null)
                return NotFound($"User with ID {id} not found.");
            return Ok(user);
        }
    }
}
