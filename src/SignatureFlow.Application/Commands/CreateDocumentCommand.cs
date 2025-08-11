using MediatR;
using SignatureFlow.Application.DTOs;

namespace SignatureFlow.Application.Commands;

/// <summary>
/// Команда для создания нового документа
/// </summary>
public class CreateDocumentCommand : IRequest<DocumentDto>
{
    /// <summary>
    /// Название документа
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание документа
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Имя файла
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// MIME тип файла
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Размер файла
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Содержимое файла
    /// </summary>
    public byte[] FileContent { get; set; } = Array.Empty<byte>();

    /// <summary>
    /// Идентификатор пользователя-создателя
    /// </summary>
    public Guid CreatedByUserId { get; set; }

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}