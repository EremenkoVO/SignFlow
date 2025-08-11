using SignatureFlow.Domain.Entities;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Domain.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с документами
/// </summary>
public interface IDocumentRepository : IBaseRepository<Document>
{
    /// <summary>
    /// Получает документы по создателю асинхронно
    /// </summary>
    /// <param name="createdByUserId">Идентификатор пользователя-создателя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция документов, созданных пользователем</returns>
    Task<IEnumerable<Document>> GetByCreatedByUserIdAsync(Guid createdByUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы по статусу асинхронно
    /// </summary>
    /// <param name="status">Статус документов</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция документов с указанным статусом</returns>
    Task<IEnumerable<Document>> GetByStatusAsync(DocumentStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы, ожидающие подписания конкретным пользователем асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция документов, ожидающих подписания</returns>
    Task<IEnumerable<Document>> GetPendingForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает просроченные документы асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция просроченных документов</returns>
    Task<IEnumerable<Document>> GetExpiredDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Поиск документов по названию асинхронно
    /// </summary>
    /// <param name="searchTerm">Поисковый запрос</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция документов, соответствующих поисковому запросу</returns>
    Task<IEnumerable<Document>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы с включенными подписями асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Документ с подписями или null, если не найден</returns>
    Task<Document?> GetWithSignaturesAsync(Guid documentId, CancellationToken cancellationToken = default);
}