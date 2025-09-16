using AutoMapper;
using MVCtemplate.Application.DTOs;
using MVCtemplate.Core.Entities;

namespace MVCtemplate.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
        }
    }
}
