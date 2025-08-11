using SignatureFlow.Domain.Enums;
using SignatureFlow.Domain.ValueObjects;

namespace SignatureFlow.Domain.Entities;

/// <summary>
/// Сущность пользователя системы
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string FirstName { get; private set; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    public string LastName { get; private set; } = string.Empty;

    /// <summary>
    /// Email адрес пользователя
    /// </summary>
    public Email Email { get; private set; } = null!;

    /// <summary>
    /// Номер телефона пользователя
    /// </summary>
    public PhoneNumber? PhoneNumber { get; private set; }

    /// <summary>
    /// Роль пользователя в системе
    /// </summary>
    public UserRole Role { get; private set; } = UserRole.User;

    /// <summary>
    /// Флаг активности пользователя
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Дата последнего входа в систему
    /// </summary>
    public DateTime? LastLoginAt { get; private set; }

    /// <summary>
    /// Коллекция документов, созданных пользователем
    /// </summary>
    public virtual ICollection<Document> CreatedDocuments { get; private set; } = new List<Document>();

    /// <summary>
    /// Коллекция подписей пользователя
    /// </summary>
    public virtual ICollection<Signature> Signatures { get; private set; } = new List<Signature>();

    /// <summary>
    /// Коллекция API ключей пользователя
    /// </summary>
    public virtual ICollection<ApiKey> ApiKeys { get; private set; } = new List<ApiKey>();

    protected User() { }

    /// <summary>
    /// Создает новый экземпляр пользователя
    /// </summary>
    /// <param name="firstName">Имя пользователя</param>
    /// <param name="lastName">Фамилия пользователя</param>
    /// <param name="email">Email адрес пользователя</param>
    /// <param name="phoneNumber">Номер телефона пользователя (необязательно)</param>
    public User(string firstName, string lastName, Email email, PhoneNumber? phoneNumber = null)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PhoneNumber = phoneNumber;
    }

    /// <summary>
    /// Обновляет профиль пользователя
    /// </summary>
    /// <param name="firstName">Новое имя пользователя</param>
    /// <param name="lastName">Новая фамилия пользователя</param>
    /// <param name="phoneNumber">Новый номер телефона пользователя</param>
    public void UpdateProfile(string firstName, string lastName, PhoneNumber? phoneNumber = null)
    {
        FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
        LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
        PhoneNumber = phoneNumber;
        UpdateTimestamp();
    }

    /// <summary>
    /// Назначает роль пользователю
    /// </summary>
    /// <param name="role">Новая роль пользователя</param>
    public void AssignRole(UserRole role)
    {
        Role = role;
        UpdateTimestamp();
    }

    /// <summary>
    /// Деактивирует пользователя
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdateTimestamp();
    }

    /// <summary>
    /// Активирует пользователя
    /// </summary>
    public void Activate()
    {
        IsActive = true;
        UpdateTimestamp();
    }

    /// <summary>
    /// Обновляет время последнего входа в систему
    /// </summary>
    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdateTimestamp();
    }

    /// <summary>
    /// Возвращает полное имя пользователя
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}