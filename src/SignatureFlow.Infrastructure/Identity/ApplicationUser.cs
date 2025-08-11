using Microsoft.AspNetCore.Identity;

namespace SignatureFlow.Infrastructure.Identity;

/// <summary>
/// Пользователь системы для ASP.NET Core Identity
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Имя пользователя
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия пользователя
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Дата регистрации пользователя
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата последнего входа в систему
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Флаг активности пользователя
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Полное имя пользователя
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}