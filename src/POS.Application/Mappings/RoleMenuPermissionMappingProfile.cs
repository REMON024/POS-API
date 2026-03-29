using AutoMapper;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Domain.Entities;
using POS.Shared.Extensions;

namespace POS.Application.Mappings;

public sealed class RoleMenuPermissionMappingProfile : Profile
{
    public RoleMenuPermissionMappingProfile()
    {
        CreateMap<RoleMenuPermission, RoleMenuPermissionDto>()
            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src => src.Role.ToSnakeCase()))
            .ForMember(dest => dest.MenuName,
                opt => opt.MapFrom(src => src.Menu.Name))
            .ForMember(dest => dest.MenuCode,
                opt => opt.MapFrom(src => src.Menu.Code));
    }
}
