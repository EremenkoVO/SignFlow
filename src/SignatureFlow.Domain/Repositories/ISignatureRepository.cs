using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.Enums;
using SignatureFlow.Domain.ValueObjects;

namespace SignatureFlow.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с подписями
/// </summary>
public interface ISignatureRepository : IBaseRepository<Signature>
{
    /// <summary>
    /// Получает подписи документа асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция подписей документа</returns>
    Task<IEnumerable<Signature>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подписи пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция подписей пользователя</returns>
    Task<IEnumerable<Signature>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подпись по токену подписания асинхронно
    /// </summary>
    /// <param name="signingToken">Токен подписания</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Подпись или null, если не найдена</returns>
    Task<Signature?> GetBySigningTokenAsync(string signingToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подписи по email подписанта асинхронно
    /// </summary>
    /// <param name="email">Email адрес подписанта</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция подписей с указанным email</returns>
    Task<IEnumerable<Signature>> GetBySignerEmailAsync(Email email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подписи по статусу асинхронно
    /// </summary>
    /// <param name="status">Статус подписей</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция подписей с указанным статусом</returns>
    Task<IEnumerable<Signature>> GetByStatusAsync(SignatureStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает просроченные подписи асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция просроченных подписей</returns>
    Task<IEnumerable<Signature>> GetExpiredSignaturesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает следующие подписи в порядке подписания для документа асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция следующих подписей для обработки</returns>
    Task<IEnumerable<Signature>> GetNextSignaturesForDocumentAsync(Guid documentId, CancellationToken cancellationToken = default);
}