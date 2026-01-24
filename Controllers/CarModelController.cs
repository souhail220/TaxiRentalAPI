using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaxiRentalAPI.Models;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.Repository.IRespository;

namespace TaxiRentalAPI.Controllers
{
    [Route("api/v{version:apiVersion}/CarModels")]
    [ApiVersion("1.0")]
    [ApiController]
    public class CarModelController : Controller
    {
        private readonly ICarModelRepository carModelRepository;
        private APIResponse _APIResponse;

        public CarModelController(ICarModelRepository _carModelRepository)
        {
            carModelRepository = _carModelRepository;
            _APIResponse = new();
        }

        [HttpGet]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        public IActionResult GetCarModels(int pageNumber = 1, int pageSize = 10)
        {
            ICollection<CarModel> carModels = carModelRepository
                .GetCarModels(pageNumber, pageSize);

            if(carModels.Count == 0)
            {
                _APIResponse.ErrorMessage.Add("No car models found.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }

            _APIResponse.Result = carModels;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpGet("model")]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        public IActionResult GetCarModelByName([FromQuery] string name)
        {
            CarModel? carModel = carModelRepository.GetCarModel(name);
            if(carModel == null)
            {
                _APIResponse.ErrorMessage.Add("Car model not found.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }
            _APIResponse.Result = carModel;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpGet("manufacturer")]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        public IActionResult GetCarModelByManufacturer(string manufacturer, int pageNumber = 1, int pageSize = 10)
        {
            ICollection<CarModel> carModels = carModelRepository
                .GetManufacturerCars(manufacturer, pageNumber, pageSize);

            if (carModels.Count == 0)
            {
                _APIResponse.ErrorMessage.Add("This manufacturer doesn't exist or doesn't have cars");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.NotFound;
                return NotFound(_APIResponse);
            }

            _APIResponse.Result = carModels;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.OK;
            return Ok(_APIResponse);
        }

        [HttpPost]
        [Authorize(Roles=("Admin"))]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        public IActionResult CreateCarModel(CarModel model)
        {
            CarModel createdModel = carModelRepository.CreateCarModel(model);
            if(createdModel == null)
            {
                _APIResponse.ErrorMessage.Add("Car model could not be created.");
                _APIResponse.IsSuccess = false;
                _APIResponse.StatusCode = System.Net.HttpStatusCode.BadRequest;
                return BadRequest(_APIResponse);
            }

            _APIResponse.Result = createdModel;
            _APIResponse.IsSuccess = true;
            _APIResponse.StatusCode = System.Net.HttpStatusCode.Created;
            return CreatedAtAction("GetCarModels", new { id = createdModel.Id }, _APIResponse);
        }
    }
}
