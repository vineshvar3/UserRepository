using AutoMapper;
using User.application.DTOs;
using UserEntity = User.Domain.Entities.User;

namespace User.application.AutoMapper
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<UserEntity, UserDto>().ReverseMap()
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Mobile))
            .ReverseMap();
           
           
        }
    }
}
