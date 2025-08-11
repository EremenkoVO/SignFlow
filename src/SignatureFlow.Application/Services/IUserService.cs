using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с пользователями
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Получает пользователя по идентификатору асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO пользователя или null, если не найден</returns>
    Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает пользователя по email адресу асинхронно
    /// </summary>
    /// <param name="email">Email адрес пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO пользователя или null, если не найден</returns>
    Task<UserDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает всех пользователей асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO пользователей</returns>
    Task<IEnumerable<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает пользователей по роли асинхронно
    /// </summary>
    /// <param name="role">Роль пользователей</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO пользователей с указанной ролью</returns>
    Task<IEnumerable<UserDto>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Поиск пользователей асинхронно
    /// </summary>
    /// <param name="searchTerm">Поисковый запрос</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO пользователей, соответствующих поиску</returns>
    Task<IEnumerable<UserDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет профиль пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="firstName">Новое имя</param>
    /// <param name="lastName">Новая фамилия</param>
    /// <param name="phoneNumber">Новый номер телефона</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновленный DTO пользователя</returns>
    Task<UserDto> UpdateProfileAsync(Guid userId, string firstName, string lastName, 
        string? phoneNumber = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Назначает роль пользователю асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="role">Новая роль</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновленный DTO пользователя</returns>
    Task<UserDto> AssignRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Деактивирует пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task DeactivateAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Активирует пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task ActivateAsync(Guid userId, CancellationToken cancellationToken = default);
}