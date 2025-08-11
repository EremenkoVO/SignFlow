using AutoMapper;
using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Entities;

namespace SignatureFlow.Application.Mappings;

/// <summary>
/// Профиль маппинга для пользователей
/// </summary>
public class UserMappingProfile : Profile
{
    /// <summary>
    /// Конфигурирует маппинг пользователей
    /// </summary>
    public UserMappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber != null ? src.PhoneNumber.Value : null))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
    }
}