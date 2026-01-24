using AutoMapper;
using TaxiRentalAPI.DTO.CarData;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;
using TaxiRentalAPI.Models.CarModels;

namespace TaxiRentalAPI.Configuration
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<UserCreate, User>();
            CreateMap<User, UserDTO>();

            CreateMap<CarCreate, Car>();
            CreateMap<Car, CarWithRegionsDto>()
                .ForMember(dest => dest.Regions,
                    opt => opt
                        .MapFrom(src => src.CarRegions.Select(cr => cr.Region).ToList())
                );

            CreateMap<User, UserDTO>().ReverseMap();
        }
    }
}
