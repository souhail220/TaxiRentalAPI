using Microsoft.EntityFrameworkCore;
using TaxiRentalAPI.DataContext;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.Repository.IRespository;

namespace TaxiRentalAPI.Repository
{
    public class CarModelRepository : ICarModelRepository
    {
        private readonly DBContext context;
        public CarModelRepository(DBContext _context)
        {
            context = _context;
        }

        public CarModel CreateCarModel(CarModel carModel)
        {
            CarModel? model = GetCarModel(carModel.Name);
            if(model != null) 
                return model;

            CarModel newModel = context.CarModels.Add(carModel).Entity;
            context.SaveChanges();
            return newModel;
        }

        public CarModel? GetCarModel(string name)
        {
            return context.CarModels
                .FirstOrDefault(cm => cm.Name.ToLower() == name.ToLower());
        }

        public CarModel? GetCarModelById(long id)
        {
            return context.CarModels
                .FirstOrDefault(cm => cm.Id == id);
        }

        public ICollection<CarModel> GetCarModels(int pageNumber, int pageSize)
        {
            return context.CarModels
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public ICollection<CarModel> GetManufacturerCars(string manufacturer, int pageNumber, int pageSize)
        {
            return context.CarModels
                .Where(cm => cm.Manufacturer.ToLower() == manufacturer.ToLower())
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}
