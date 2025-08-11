using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.ValueObjects;

namespace SignatureFlow.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с пользователями
/// </summary>
public interface IUserRepository : IBaseRepository<User>
{
    /// <summary>
    /// Получает пользователя по email адресу асинхронно
    /// </summary>
    /// <param name="email">Email адрес пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Пользователь или null, если не найден</returns>
    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование пользователя с указанным email адресом асинхронно
    /// </summary>
    /// <param name="email">Email адрес для проверки</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если пользователь с таким email существует, иначе false</returns>
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает пользователей по роли асинхронно
    /// </summary>
    /// <param name="role">Роль пользователей</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция пользователей с указанной ролью</returns>
    Task<IEnumerable<User>> GetByRoleAsync(string role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает активных пользователей асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция активных пользователей</returns>
    Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Поиск пользователей по имени или email асинхронно
    /// </summary>
    /// <param name="searchTerm">Поисковый запрос</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция пользователей, соответствующих поисковому запросу</returns>
    Task<IEnumerable<User>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
}