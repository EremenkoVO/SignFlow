using SignatureFlow.Domain.Enums;
using SignatureFlow.Domain.ValueObjects;

namespace SignatureFlow.Domain.Entities;

/// <summary>
/// Сущность подписи документа
/// </summary>
public class Signature : BaseEntity
{
    /// <summary>
    /// Идентификатор документа
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Документ, к которому относится подпись
    /// </summary>
    public virtual Document Document { get; private set; } = null!;

    /// <summary>
    /// Идентификатор пользователя-подписанта (может быть null для внешних пользователей)
    /// </summary>
    public Guid? SignerUserId { get; private set; }

    /// <summary>
    /// Пользователь-подписант
    /// </summary>
    public virtual User? SignerUser { get; private set; }

    /// <summary>
    /// Имя подписанта (для внешних пользователей)
    /// </summary>
    public string SignerName { get; private set; } = string.Empty;

    /// <summary>
    /// Email подписанта
    /// </summary>
    public Email SignerEmail { get; private set; } = null!;

    /// <summary>
    /// Номер телефона подписанта (необязательно)
    /// </summary>
    public PhoneNumber? SignerPhoneNumber { get; private set; }

    /// <summary>
    /// Тип подписи
    /// </summary>
    public SignatureType SignatureType { get; private set; }

    /// <summary>
    /// Статус подписи
    /// </summary>
    public SignatureStatus Status { get; private set; } = SignatureStatus.Pending;

    /// <summary>
    /// Данные подписи (криптографическая подпись, изображение и т.д.)
    /// </summary>
    public string? SignatureData { get; private set; }

    /// <summary>
    /// Метаданные подписи (IP адрес, устройство и т.д.)
    /// </summary>
    public string? SignatureMetadata { get; private set; }

    /// <summary>
    /// Дата и время подписания
    /// </summary>
    public DateTime? SignedAt { get; private set; }

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Причина отклонения (если применимо)
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Токен для подписания без аутентификации
    /// </summary>
    public string? SigningToken { get; private set; }

    /// <summary>
    /// Порядковый номер подписи в процессе подписания
    /// </summary>
    public int SigningOrder { get; private set; }

    protected Signature() { }

    /// <summary>
    /// Создает новый экземпляр подписи для зарегистрированного пользователя
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="signerUserId">Идентификатор пользователя-подписанта</param>
    /// <param name="signatureType">Тип подписи</param>
    /// <param name="signingOrder">Порядковый номер подписи</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    public Signature(Guid documentId, Guid signerUserId, SignatureType signatureType, 
        int signingOrder, DateTime? expiresAt = null)
    {
        DocumentId = documentId;
        SignerUserId = signerUserId;
        SignatureType = signatureType;
        SigningOrder = signingOrder;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Создает новый экземпляр подписи для внешнего пользователя
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="signerName">Имя подписанта</param>
    /// <param name="signerEmail">Email подписанта</param>
    /// <param name="signatureType">Тип подписи</param>
    /// <param name="signingOrder">Порядковый номер подписи</param>
    /// <param name="signerPhoneNumber">Номер телефона подписанта</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    public Signature(Guid documentId, string signerName, Email signerEmail, SignatureType signatureType,
        int signingOrder, PhoneNumber? signerPhoneNumber = null, DateTime? expiresAt = null)
    {
        DocumentId = documentId;
        SignerName = signerName ?? throw new ArgumentNullException(nameof(signerName));
        SignerEmail = signerEmail ?? throw new ArgumentNullException(nameof(signerEmail));
        SignerPhoneNumber = signerPhoneNumber;
        SignatureType = signatureType;
        SigningOrder = signingOrder;
        ExpiresAt = expiresAt;
        SigningToken = Guid.NewGuid().ToString("N");
    }

    /// <summary>
    /// Подписывает документ
    /// </summary>
    /// <param name="signatureData">Данные подписи</param>
    /// <param name="metadata">Метаданные подписи</param>
    public void Sign(string signatureData, string? metadata = null)
    {
        if (Status != SignatureStatus.Pending)
            throw new InvalidOperationException("Подпись уже была обработана");

        if (IsExpired)
            throw new InvalidOperationException("Срок подписания истек");

        Status = SignatureStatus.Signed;
        SignatureData = signatureData;
        SignatureMetadata = metadata;
        SignedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отклоняет подписание
    /// </summary>
    /// <param name="reason">Причина отклонения</param>
    public void Reject(string reason)
    {
        if (Status != SignatureStatus.Pending)
            throw new InvalidOperationException("Подпись уже была обработана");

        Status = SignatureStatus.Rejected;
        RejectionReason = reason;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отмечает подпись как просроченную
    /// </summary>
    public void MarkAsExpired()
    {
        if (Status == SignatureStatus.Pending)
        {
            Status = SignatureStatus.Expired;
            UpdateTimestamp();
        }
    }

    /// <summary>
    /// Проверяет, истек ли срок подписания
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    /// <summary>
    /// Проверяет, является ли подпись внешней (для незарегистрированного пользователя)
    /// </summary>
    public bool IsExternal => !SignerUserId.HasValue;
}