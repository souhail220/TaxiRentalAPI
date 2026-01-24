using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Repository.IRespository
{
    public interface ICarModelRepository
    {
        CarModel? GetCarModel(string name);
        CarModel? GetCarModelById(long id);
        ICollection<CarModel> GetManufacturerCars(string manufacturer, int pageNumber, int pageSize);
        ICollection<CarModel> GetCarModels(int pageNumber, int pageSize);
        CarModel CreateCarModel(CarModel carModel);
    }
}
