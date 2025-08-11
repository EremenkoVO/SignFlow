using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.DTOs;

/// <summary>
/// DTO для представления подписи
/// </summary>
public class SignatureDto
{
    /// <summary>
    /// Идентификатор подписи
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор документа
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Пользователь-подписант (может быть null для внешних пользователей)
    /// </summary>
    public UserDto? SignerUser { get; set; }

    /// <summary>
    /// Имя подписанта
    /// </summary>
    public string SignerName { get; set; } = string.Empty;

    /// <summary>
    /// Email подписанта
    /// </summary>
    public string SignerEmail { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона подписанта
    /// </summary>
    public string? SignerPhoneNumber { get; set; }

    /// <summary>
    /// Тип подписи
    /// </summary>
    public SignatureType SignatureType { get; set; }

    /// <summary>
    /// Статус подписи
    /// </summary>
    public SignatureStatus Status { get; set; }

    /// <summary>
    /// Дата и время подписания
    /// </summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Причина отклонения
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Порядковый номер подписи
    /// </summary>
    public int SigningOrder { get; set; }

    /// <summary>
    /// Флаг истечения срока подписания
    /// </summary>
    public bool IsExpired { get; set; }

    /// <summary>
    /// Флаг внешней подписи
    /// </summary>
    public bool IsExternal { get; set; }

    /// <summary>
    /// Дата создания подписи
    /// </summary>
    public DateTime CreatedAt { get; set; }
}