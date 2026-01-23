using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Repository.IRespository
{
    public interface ICarRepository
    {
        Task<bool> IsCarAvailable(long carId, DateTime startDate, DateTime endDate);
        Task<List<Car>> GetUserCars(long userId);
    }
}
