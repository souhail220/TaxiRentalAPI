using Asp.Versioning;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaxiRentalAPI.DTO.CarData;
using TaxiRentalAPI.Models;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.Repository.IRespository;

namespace TaxiRentalAPI.Controllers
{
    [Route("api/v{version:apiVersion}/Cars")]
    [ApiVersion("1.0")]
    [ApiController]
    public class CarController : Controller
    {
        private readonly ICarRepository carRepository;
        private APIResponse _APIResponse;

        public CarController(ICarRepository _carRepository)
        {
            carRepository = _carRepository;
            _APIResponse = new();
        }

        [HttpPost]
        public IActionResult createCar(CarCreate carCreate)
        {
            try
            {
                long carId = carRepository.CreateCar(carCreate).Result;
                _APIResponse.Result = carId;
                _APIResponse.IsSuccess = true;
                return Created($"api/v1.0/UserAuth/cars/{carId}", _APIResponse);
            }
            catch (Exception ex)
            {
                _APIResponse.IsSuccess = false;
                _APIResponse.ErrorMessage.Add(ex.Message);
                return BadRequest(_APIResponse);
            }
        }

        [HttpGet("users")]
        public IActionResult GetUserCar(long userId)
        {
            ICollection<CarWithRegionsDto> cars = carRepository.GetUserCars(userId);
            _APIResponse.Result = cars;
            _APIResponse.IsSuccess = true;
            return Ok(_APIResponse);
        }

        [HttpGet("{carId}")]
        public IActionResult GetCarById(long carId)
        {
            CarWithRegionsDto? car = carRepository.GetCarById(carId).Result;
            if (car == null)
            {
                _APIResponse.IsSuccess = false;
                _APIResponse.ErrorMessage.Add("Car not found");
                return NotFound(_APIResponse);
            }
            _APIResponse.Result = car;
            _APIResponse.IsSuccess = true;
            return Ok(_APIResponse);
        }
    }
}
