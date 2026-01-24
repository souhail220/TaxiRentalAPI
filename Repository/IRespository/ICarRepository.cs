using TaxiRentalAPI.DTO.CarData;
using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Repository.IRespository
{
    public interface ICarRepository
    {
        Task<bool> IsCarAvailable(long carId, DateTime startDate, DateTime endDate);
        List<CarWithRegionsDto> GetUserCars(long userId);
        Task<CarWithRegionsDto?> GetCarById(long carId);
        Task<long> CreateCar(CarCreate car);
    }
}
