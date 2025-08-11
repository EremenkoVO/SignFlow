using AutoMapper;
using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Entities;

namespace SignatureFlow.Application.Mappings;

/// <summary>
/// Профиль маппинга для документов
/// </summary>
public class DocumentMappingProfile : Profile
{
    /// <summary>
    /// Конфигурирует маппинг документов
    /// </summary>
    public DocumentMappingProfile()
    {
        CreateMap<Document, DocumentDto>();
    }
}