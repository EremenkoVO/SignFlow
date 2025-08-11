using MediatR;
using SignatureFlow.Application.DTOs;

namespace SignatureFlow.Application.Commands;

/// <summary>
/// Команда для подписания документа
/// </summary>
public class SignDocumentCommand : IRequest<SignatureDto>
{
    /// <summary>
    /// Идентификатор подписи
    /// </summary>
    public Guid SignatureId { get; set; }

    /// <summary>
    /// Данные подписи
    /// </summary>
    public string SignatureData { get; set; } = string.Empty;

    /// <summary>
    /// Метаданные подписи
    /// </summary>
    public string? SignatureMetadata { get; set; }

    /// <summary>
    /// Токен подписания (для внешних пользователей)
    /// </summary>
    public string? SigningToken { get; set; }
}