using MediatR;
using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.Commands;

/// <summary>
/// Команда для добавления подписи к документу
/// </summary>
public class AddSignatureCommand : IRequest<SignatureDto>
{
    /// <summary>
    /// Идентификатор документа
    /// </summary>
    public Guid DocumentId { get; set; }

    /// <summary>
    /// Идентификатор пользователя-подписанта (для зарегистрированных пользователей)
    /// </summary>
    public Guid? SignerUserId { get; set; }

    /// <summary>
    /// Имя подписанта (для внешних пользователей)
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
    /// Порядковый номер подписи
    /// </summary>
    public int SigningOrder { get; set; }

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; set; }
}