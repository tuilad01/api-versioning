using AutoMapper;

namespace api_versioning.Data
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.EmailPhone, opt => opt.MapFrom(src => $"{src.Email} - {src.Phone}"));
        }
    }
}
