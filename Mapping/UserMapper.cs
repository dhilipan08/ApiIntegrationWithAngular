using AutoMapper;
using APIProject.DTO;
using APIProject.Models;

namespace APIProject.Mappings
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<User, CreateUserDTO>().ReverseMap();
            CreateMap<User, GetAllUserDTO>().ReverseMap();
        }
    }
}
