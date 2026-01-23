using AutoMapper;
using TaxiRentalAPI.DTO.UserData;
using TaxiRentalAPI.Models;

namespace TaxiRentalAPI.Configuration
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<UserCreate, User>();
            CreateMap<User, UserDTO>();

            CreateMap<User, UserDTO>().ReverseMap();
        }
    }
}
