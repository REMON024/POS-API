using AutoMapper;
using POS.Application.DTOs.Auth;
using POS.Domain.Entities;

namespace POS.Application.Mappings;

public sealed class AuthMappingProfile : Profile
{
    public AuthMappingProfile()
    {
        CreateMap<ApplicationUser, CurrentUserDto>()
            .ForMember(dest => dest.Id,        opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Email,     opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName,  opt => opt.MapFrom(src => src.LastName))
            .ForMember(dest => dest.Roles,     opt => opt.Ignore()); // roles fetched separately
    }
}
