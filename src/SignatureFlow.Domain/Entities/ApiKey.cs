namespace SignatureFlow.Domain.Entities;

/// <summary>
/// Сущность API ключа для внешних интеграций
/// </summary>
public class ApiKey : BaseEntity
{
    /// <summary>
    /// Название API ключа
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Значение API ключа
    /// </summary>
    public string KeyValue { get; private set; } = string.Empty;

    /// <summary>
    /// Хэш API ключа для безопасного хранения
    /// </summary>
    public string KeyHash { get; private set; } = string.Empty;

    /// <summary>
    /// Идентификатор пользователя, создавшего ключ
    /// </summary>
    public Guid CreatedByUserId { get; private set; }

    /// <summary>
    /// Пользователь, создавший ключ
    /// </summary>
    public virtual User CreatedByUser { get; private set; } = null!;

    /// <summary>
    /// Флаг активности ключа
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Дата истечения срока действия ключа
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Дата последнего использования ключа
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// Количество использований ключа
    /// </summary>
    public long UsageCount { get; private set; } = 0;

    /// <summary>
    /// Разрешения для API ключа (JSON строка)
    /// </summary>
    public string? Permissions { get; private set; }

    protected ApiKey() { }

    /// <summary>
    /// Создает новый экземпляр API ключа
    /// </summary>
    /// <param name="name">Название ключа</param>
    /// <param name="keyValue">Значение ключа</param>
    /// <param name="keyHash">Хэш ключа</param>
    /// <param name="createdByUserId">Идентификатор создателя</param>
    /// <param name="expiresAt">Дата истечения срока действия</param>
    /// <param name="permissions">Разрешения ключа</param>
    public ApiKey(string name, string keyValue, string keyHash, Guid createdByUserId,
        DateTime? expiresAt = null, string? permissions = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        KeyValue = keyValue ?? throw new ArgumentNullException(nameof(keyValue));
        KeyHash = keyHash ?? throw new ArgumentNullException(nameof(keyHash));
        CreatedByUserId = createdByUserId;
        ExpiresAt = expiresAt;
        Permissions = permissions;
    }

    /// <summary>
    /// Обновляет информацию о ключе
    /// </summary>
    /// <param name="name">Новое название ключа</param>
    /// <param name="expiresAt">Новая дата истечения срока действия</param>
    /// <param name="permissions">Новые разрешения</param>
    public void UpdateInfo(string name, DateTime? expiresAt = null, string? permissions = null)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ExpiresAt = expiresAt;
        Permissions = permissions;
        UpdateTimestamp();
    }

    /// <summary>
    /// Деактивирует API ключ
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    /// <summary>
    /// Активирует API ключ
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    /// <summary>
    /// Отмечает использование API ключа
    /// </summary>
    public void RecordUsage()
    {
        LastUsedAt = DateTime.UtcNow;
        UsageCount++;
        UpdateTimestamp();
    }

    /// <summary>
    /// Проверяет, истек ли срок действия ключа
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    /// <summary>
    /// Проверяет, действителен ли ключ
    /// </summary>
    public bool IsValid => IsActive && !IsExpired;
}