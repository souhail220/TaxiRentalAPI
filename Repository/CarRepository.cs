using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaxiRentalAPI.DataContext;
using TaxiRentalAPI.DTO.CarData;
using TaxiRentalAPI.Models.CarModels;
using TaxiRentalAPI.Repository.IRespository;

namespace TaxiRentalAPI.Repository
{
    public class CarRepository : ICarRepository
    {
        private readonly DBContext context;
        private readonly ICarModelRepository carModelRepository;
        private readonly IMapper mapper;
        public CarRepository(DBContext _context, ICarModelRepository carModelRepository, IMapper mapper)
        {
            context = _context;
            this.carModelRepository = carModelRepository;
            this.mapper = mapper;
        }

        private ICollection<Region> ValidateRegion(ICollection<long> regionIds)
        {
            return context.Regions
                .Where(r => regionIds.Contains(r.Id))
                .ToList();
        }

        public async Task<long> CreateCar(CarCreate car)
        {
            // Validate regions
            ICollection<Region> regions = ValidateRegion(car.regionIds);
            if(regions.Count != car.regionIds.Count)
            {
                throw new Exception("One or more regions are invalid.");
            }

            // Validate Car Model
            CarModel? carModel = carModelRepository.GetCarModelById(car.ModelId);
            if(carModel == null)
            {
                throw new Exception("model doesn't exist");
            }

            // Create Car entity
            Car newCar = mapper.Map<Car>(car);
            context.Cars.Add(newCar);
            context.SaveChanges();

            ICollection<CarRegion> carRegions = regions.Select(r => new CarRegion
                {
                    CarId = newCar.Id,
                    RegionId = r.Id
                })
                .ToList();
            await context.CarRegions.AddRangeAsync(carRegions);
            await context.SaveChangesAsync();
            return newCar.Id;
        }

        public async Task<CarWithRegionsDto?> GetCarById(long carId)
        {
            Car? car = await context.Cars
                .Include(c => c.CarRegions)
                .ThenInclude(cr => cr.Region)
        .       FirstOrDefaultAsync(c => c.Id == carId);
            if(car == null )
                return null;

            return mapper.Map<CarWithRegionsDto>(car);
        }

        public List<CarWithRegionsDto> GetUserCars(long userId)
        {
            List<Car> cars = context.Cars
                .Where(c => c.UserId == userId)
                .Include(c => c.CarRegions)
                .ThenInclude(cr => cr.Region)
                .ToList();

            List<CarWithRegionsDto> list = mapper.Map<List<CarWithRegionsDto>>(cars);
            return list;
        }

        // Implementation pending for Booking repository
        public Task<bool> IsCarAvailable(long carId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }
    }
}
