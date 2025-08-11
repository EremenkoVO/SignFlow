namespace SignatureFlow.Domain.Repositories;

/// <summary>
/// Интерфейс Unit of Work для управления транзакциями
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Репозиторий пользователей
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// Репозиторий документов
    /// </summary>
    IDocumentRepository Documents { get; }

    /// <summary>
    /// Репозиторий подписей
    /// </summary>
    ISignatureRepository Signatures { get; }

    /// <summary>
    /// Репозиторий API ключей
    /// </summary>
    IApiKeyRepository ApiKeys { get; }

    /// <summary>
    /// Сохраняет все изменения в базе данных асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Количество затронутых записей</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Начинает новую транзакцию асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Подтверждает текущую транзакцию асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Откатывает текущую транзакцию асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}