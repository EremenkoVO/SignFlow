using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с документами
/// </summary>
public interface IDocumentService
{
    /// <summary>
    /// Создает новый документ асинхронно
    /// </summary>
    /// <param name="title">Название документа</param>
    /// <param name="fileName">Имя файла</param>
    /// <param name="contentType">MIME тип файла</param>
    /// <param name="fileContent">Содержимое файла</param>
    /// <param name="createdByUserId">Идентификатор создателя</param>
    /// <param name="description">Описание документа</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO созданного документа</returns>
    Task<DocumentDto> CreateAsync(string title, string fileName, string contentType, 
        byte[] fileContent, Guid createdByUserId, string? description = null, 
        DateTime? expiresAt = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документ по идентификатору асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO документа или null, если не найден</returns>
    Task<DocumentDto?> GetByIdAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO документов пользователя</returns>
    Task<IEnumerable<DocumentDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы по статусу асинхронно
    /// </summary>
    /// <param name="status">Статус документов</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO документов с указанным статусом</returns>
    Task<IEnumerable<DocumentDto>> GetByStatusAsync(DocumentStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает документы, ожидающие подписания пользователем асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO документов, ожидающих подписания</returns>
    Task<IEnumerable<DocumentDto>> GetPendingForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Поиск документов асинхронно
    /// </summary>
    /// <param name="searchTerm">Поисковый запрос</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO документов, соответствующих поиску</returns>
    Task<IEnumerable<DocumentDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    /// <summary>
    /// Отправляет документ на подписание асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновленный DTO документа</returns>
    Task<DocumentDto> SendForSigningAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Архивирует документ асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task ArchiveAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает содержимое файла документа асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Содержимое файла</returns>
    Task<byte[]> GetFileContentAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет статус просроченных документов асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task UpdateExpiredDocumentsAsync(CancellationToken cancellationToken = default);
}