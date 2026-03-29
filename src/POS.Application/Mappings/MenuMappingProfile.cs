using AutoMapper;
using POS.Application.DTOs.Menus;
using POS.Domain.Entities;

namespace POS.Application.Mappings;

public sealed class MenuMappingProfile : Profile
{
    public MenuMappingProfile()
    {
        CreateMap<Menu, MenuDto>();

        CreateMap<Menu, MenuTreeDto>()
            .ForMember(dest => dest.Children,
                opt => opt.MapFrom(src => src.Children));
    }
}
