using AutoMapper;
using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Entities;

namespace SignatureFlow.Application.Mappings;

/// <summary>
/// Профиль маппинга для подписей
/// </summary>
public class SignatureMappingProfile : Profile
{
    /// <summary>
    /// Конфигурирует маппинг подписей
    /// </summary>
    public SignatureMappingProfile()
    {
        CreateMap<Signature, SignatureDto>()
            .ForMember(dest => dest.SignerEmail, opt => opt.MapFrom(src => src.SignerEmail.Value))
            .ForMember(dest => dest.SignerPhoneNumber, opt => opt.MapFrom(src => src.SignerPhoneNumber != null ? src.SignerPhoneNumber.Value : null));
    }
}