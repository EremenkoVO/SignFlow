namespace SignatureFlow.Domain.Entities;

/// <summary>
/// Сущность рабочего процесса подписания документа
/// </summary>
public class SigningWorkflow : BaseEntity
{
    /// <summary>
    /// Идентификатор документа
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Документ, к которому относится рабочий процесс
    /// </summary>
    public virtual Document Document { get; private set; } = null!;

    /// <summary>
    /// Название рабочего процесса
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Описание рабочего процесса
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Флаг последовательного подписания (если true, подписи должны быть в определенном порядке)
    /// </summary>
    public bool IsSequential { get; private set; }

    /// <summary>
    /// Флаг автоматического завершения после получения всех подписей
    /// </summary>
    public bool AutoCompleteOnAllSignatures { get; private set; } = true;

    /// <summary>
    /// Минимальное количество подписей для завершения процесса
    /// </summary>
    public int MinimumSignaturesRequired { get; private set; } = 1;

    /// <summary>
    /// Дата начала процесса подписания
    /// </summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>
    /// Дата завершения процесса подписания
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Флаг активности рабочего процесса
    /// </summary>
    public bool IsActive { get; private set; } = true;

    protected SigningWorkflow() { }

    /// <summary>
    /// Создает новый экземпляр рабочего процесса подписания
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="name">Название рабочего процесса</param>
    /// <param name="isSequential">Флаг последовательного подписания</param>
    /// <param name="minimumSignaturesRequired">Минимальное количество подписей</param>
    /// <param name="description">Описание рабочего процесса</param>
    /// <param name="autoCompleteOnAllSignatures">Флаг автоматического завершения</param>
    public SigningWorkflow(Guid documentId, string name, bool isSequential = false, 
        int minimumSignaturesRequired = 1, string? description = null, 
        bool autoCompleteOnAllSignatures = true)
    {
        DocumentId = documentId;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        IsSequential = isSequential;
        MinimumSignaturesRequired = minimumSignaturesRequired;
        Description = description;
        AutoCompleteOnAllSignatures = autoCompleteOnAllSignatures;
    }

    /// <summary>
    /// Запускает рабочий процесс подписания
    /// </summary>
    public void Start()
    {
        if (StartedAt.HasValue)
            throw new InvalidOperationException("Рабочий процесс уже был запущен");

        StartedAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Завершает рабочий процесс подписания
    /// </summary>
    public void Complete()
    {
        if (CompletedAt.HasValue)
            throw new InvalidOperationException("Рабочий процесс уже был завершен");

        CompletedAt = DateTime.UtcNow;
        IsActive = false;
        UpdateTimestamp();
    }

    /// <summary>
    /// Деактивирует рабочий процесс
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    /// <summary>
    /// Активирует рабочий процесс
    /// </summary>
    public void Activate()
    {
        if (CompletedAt.HasValue)
            throw new InvalidOperationException("Завершенный рабочий процесс нельзя активировать");

        IsActive = true;
        UpdateTimestamp();
    }

    /// <summary>
    /// Обновляет настройки рабочего процесса
    /// </summary>
    /// <param name="name">Новое название</param>
    /// <param name="description">Новое описание</param>
    /// <param name="isSequential">Новый флаг последовательности</param>
    /// <param name="minimumSignaturesRequired">Новое минимальное количество подписей</param>
    /// <param name="autoCompleteOnAllSignatures">Новый флаг автозавершения</param>
    public void UpdateSettings(string name, string? description = null, bool? isSequential = null,
        int? minimumSignaturesRequired = null, bool? autoCompleteOnAllSignatures = null)
    {
        if (StartedAt.HasValue)
            throw new InvalidOperationException("Нельзя изменить настройки запущенного рабочего процесса");

        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        
        if (isSequential.HasValue)
            IsSequential = isSequential.Value;
        
        if (minimumSignaturesRequired.HasValue)
            MinimumSignaturesRequired = minimumSignaturesRequired.Value;
        
        if (autoCompleteOnAllSignatures.HasValue)
            AutoCompleteOnAllSignatures = autoCompleteOnAllSignatures.Value;

        UpdateTimestamp();
    }

    /// <summary>
    /// Проверяет, запущен ли рабочий процесс
    /// </summary>
    public bool IsStarted => StartedAt.HasValue;

    /// <summary>
    /// Проверяет, завершен ли рабочий процесс
    /// </summary>
    public bool IsCompleted => CompletedAt.HasValue;
}