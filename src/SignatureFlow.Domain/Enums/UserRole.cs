namespace SignatureFlow.Domain.Enums;

/// <summary>
/// Роли пользователей в системе
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Обычный пользователь
    /// </summary>
    User = 0,

    /// <summary>
    /// Администратор системы
    /// </summary>
    Administrator = 1,

    /// <summary>
    /// Модератор
    /// </summary>
    Moderator = 2
}