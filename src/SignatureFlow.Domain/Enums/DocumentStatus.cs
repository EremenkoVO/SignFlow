namespace SignatureFlow.Domain.Enums;

/// <summary>
/// Статус документа в процессе подписания
/// </summary>
public enum DocumentStatus
{
    /// <summary>
    /// Черновик - документ создан, но еще не отправлен на подписание
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Ожидает подписания - документ отправлен на подписание
    /// </summary>
    PendingSignature = 1,

    /// <summary>
    /// Частично подписан - некоторые подписи получены, но процесс еще не завершен
    /// </summary>
    PartiallySignned = 2,

    /// <summary>
    /// Полностью подписан - все необходимые подписи получены
    /// </summary>
    FullySignned = 3,

    /// <summary>
    /// Отклонен - подписание было отклонено одним из участников
    /// </summary>
    Rejected = 4,

    /// <summary>
    /// Истек срок действия - время на подписание истекло
    /// </summary>
    Expired = 5,

    /// <summary>
    /// Архивирован - документ перемещен в архив
    /// </summary>
    Archived = 6
}