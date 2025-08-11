using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Domain.Entities;

/// <summary>
/// Сущность документа для подписания
/// </summary>
public class Document : BaseEntity
{
    /// <summary>
    /// Название документа
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Описание документа
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Имя файла документа
    /// </summary>
    public string FileName { get; private set; } = string.Empty;

    /// <summary>
    /// MIME тип файла документа
    /// </summary>
    public string ContentType { get; private set; } = string.Empty;

    /// <summary>
    /// Размер файла в байтах
    /// </summary>
    public long FileSize { get; private set; }

    /// <summary>
    /// Путь к файлу документа в хранилище
    /// </summary>
    public string FilePath { get; private set; } = string.Empty;

    /// <summary>
    /// Хэш файла для проверки целостности
    /// </summary>
    public string FileHash { get; private set; } = string.Empty;

    /// <summary>
    /// Статус документа
    /// </summary>
    public DocumentStatus Status { get; private set; } = DocumentStatus.Draft;

    /// <summary>
    /// Идентификатор пользователя, создавшего документ
    /// </summary>
    public Guid CreatedByUserId { get; private set; }

    /// <summary>
    /// Пользователь, создавший документ
    /// </summary>
    public virtual User CreatedByUser { get; private set; } = null!;

    /// <summary>
    /// Дата истечения срока подписания
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Дата завершения подписания
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Коллекция подписей документа
    /// </summary>
    public virtual ICollection<Signature> Signatures { get; private set; } = new List<Signature>();

    /// <summary>
    /// Коллекция участников процесса подписания
    /// </summary>
    public virtual ICollection<SigningWorkflow> SigningWorkflows { get; private set; } = new List<SigningWorkflow>();

    protected Document() { }

    /// <summary>
    /// Создает новый экземпляр документа
    /// </summary>
    /// <param name="title">Название документа</param>
    /// <param name="fileName">Имя файла</param>
    /// <param name="contentType">MIME тип файла</param>
    /// <param name="fileSize">Размер файла</param>
    /// <param name="filePath">Путь к файлу</param>
    /// <param name="fileHash">Хэш файла</param>
    /// <param name="createdByUserId">Идентификатор создателя</param>
    /// <param name="description">Описание документа</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    public Document(string title, string fileName, string contentType, long fileSize, 
        string filePath, string fileHash, Guid createdByUserId, string? description = null, 
        DateTime? expiresAt = null)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
        ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
        FileSize = fileSize;
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        FileHash = fileHash ?? throw new ArgumentNullException(nameof(fileHash));
        CreatedByUserId = createdByUserId;
        Description = description;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Обновляет информацию о документе
    /// </summary>
    /// <param name="title">Новое название документа</param>
    /// <param name="description">Новое описание документа</param>
    public void UpdateInfo(string title, string? description = null)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отправляет документ на подписание
    /// </summary>
    public void SendForSigning()
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Только черновики могут быть отправлены на подписание");

        Status = DocumentStatus.PendingSignature;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отмечает документ как частично подписанный
    /// </summary>
    public void MarkAsPartiallySignned()
    {
        Status = DocumentStatus.PartiallySignned;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отмечает документ как полностью подписанный
    /// </summary>
    public void MarkAsFullySignned()
    {
        Status = DocumentStatus.FullySignned;
        CompletedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отклоняет документ
    /// </summary>
    public void Reject()
    {
        Status = DocumentStatus.Rejected;
        CompletedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отмечает документ как просроченный
    /// </summary>
    public void MarkAsExpired()
    {
        Status = DocumentStatus.Expired;
        CompletedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Архивирует документ
    /// </summary>
    public void Archive()
    {
        Status = DocumentStatus.Archived;
        UpdateTimestamp();
    }

    /// <summary>
    /// Проверяет, истек ли срок подписания документа
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    /// <summary>
    /// Проверяет, завершен ли процесс подписания документа
    /// </summary>
    public bool IsCompleted => Status == DocumentStatus.FullySignned || 
                              Status == DocumentStatus.Rejected || 
                              Status == DocumentStatus.Expired;
}