using SignatureFlow.Domain.Entities;

namespace SignatureFlow.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с API ключами
/// </summary>
public interface IApiKeyRepository : IBaseRepository<ApiKey>
{
    /// <summary>
    /// Получает API ключ по хэшу асинхронно
    /// </summary>
    /// <param name="keyHash">Хэш ключа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>API ключ или null, если не найден</returns>
    Task<ApiKey?> GetByKeyHashAsync(string keyHash, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает API ключи пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция API ключей пользователя</returns>
    Task<IEnumerable<ApiKey>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает активные API ключи пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция активных API ключей пользователя</returns>
    Task<IEnumerable<ApiKey>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает просроченные API ключи асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция просроченных API ключей</returns>
    Task<IEnumerable<ApiKey>> GetExpiredKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет существование активного API ключа с указанным хэшем асинхронно
    /// </summary>
    /// <param name="keyHash">Хэш ключа для проверки</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если активный ключ с таким хэшем существует, иначе false</returns>
    Task<bool> IsValidKeyAsync(string keyHash, CancellationToken cancellationToken = default);
}