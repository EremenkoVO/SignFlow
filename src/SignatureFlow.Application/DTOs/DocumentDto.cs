using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.DTOs;

/// <summary>
/// DTO для представления документа
/// </summary>
public class DocumentDto
{
    /// <summary>
    /// Идентификатор документа
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название документа
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Описание документа
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Имя файла документа
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// MIME тип файла
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Размер файла в байтах
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Статус документа
    /// </summary>
    public DocumentStatus Status { get; set; }

    /// <summary>
    /// Пользователь, создавший документ
    /// </summary>
    public UserDto CreatedByUser { get; set; } = null!;

    /// <summary>
    /// Дата создания документа
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Дата завершения подписания
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Коллекция подписей документа
    /// </summary>
    public List<SignatureDto> Signatures { get; set; } = new();

    /// <summary>
    /// Флаг истечения срока подписания
    /// </summary>
    public bool IsExpired { get; set; }

    /// <summary>
    /// Флаг завершения подписания
    /// </summary>
    public bool IsCompleted { get; set; }
}