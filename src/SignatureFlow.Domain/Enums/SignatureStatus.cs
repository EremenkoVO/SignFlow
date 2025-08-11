namespace SignatureFlow.Domain.Enums;

/// <summary>
/// Статус подписи
/// </summary>
public enum SignatureStatus
{
    /// <summary>
    /// Ожидает подписания
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Подписано
    /// </summary>
    Signed = 1,

    /// <summary>
    /// Отклонено
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Истек срок действия
    /// </summary>
    Expired = 3
}