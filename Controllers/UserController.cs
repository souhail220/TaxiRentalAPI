using Microsoft.AspNetCore.Mvc;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;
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
        private readonly IUserRepository userRepository;
        private APIResponse _APIResponse;

        public UserController(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
            _APIResponse = new();
        }

        // CRUD

        [HttpPost("login")]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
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
            return Created($"api/v1.0/UserAuth/users/{response.User}", _APIResponse);
        }

        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetUsers()
        {
            List<UserDTO> users = await userRepository.GetUsers();
            if(users.Count == 0)
            {
                _APIResponse.ErrorMessage.Add("No users found.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }
            
            _APIResponse.Result = users;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpGet("users/{id}")]
        [Authorize]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetUser(long id)
        {
            UserDTO? user = await userRepository.GetUserById(id);
            if(user == null)
            {
                _APIResponse.ErrorMessage.Add($"User with {id} not found.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }

            _APIResponse.Result = user;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpPut("users/{id}")]
        [Authorize]
        [Produces("application/json")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateProfile(long id, UserDTO user)
        {
            UserDTO? updatedUser = await userRepository.UpdateUserProfile(id, user);
            if(updatedUser == null)
            {
                _APIResponse.ErrorMessage.Add($"User with {user.UserId} not found.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }

            _APIResponse.Result = updatedUser;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }
    }
}
