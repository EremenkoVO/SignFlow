using SignatureFlow.Application.DTOs;
using SignatureFlow.Domain.Enums;

namespace SignatureFlow.Application.Services;

/// <summary>
/// Интерфейс сервиса для работы с подписями
/// </summary>
public interface ISignatureService
{
    /// <summary>
    /// Добавляет подпись к документу асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="signerUserId">Идентификатор пользователя-подписанта</param>
    /// <param name="signatureType">Тип подписи</param>
    /// <param name="signingOrder">Порядковый номер подписи</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO созданной подписи</returns>
    Task<SignatureDto> AddSignatureAsync(Guid documentId, Guid signerUserId, SignatureType signatureType,
        int signingOrder, DateTime? expiresAt = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет внешнюю подпись к документу асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="signerName">Имя подписанта</param>
    /// <param name="signerEmail">Email подписанта</param>
    /// <param name="signatureType">Тип подписи</param>
    /// <param name="signingOrder">Порядковый номер подписи</param>
    /// <param name="signerPhoneNumber">Номер телефона подписанта</param>
    /// <param name="expiresAt">Дата истечения срока подписания</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO созданной подписи</returns>
    Task<SignatureDto> AddExternalSignatureAsync(Guid documentId, string signerName, string signerEmail,
        SignatureType signatureType, int signingOrder, string? signerPhoneNumber = null, 
        DateTime? expiresAt = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Подписывает документ асинхронно
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    /// <param name="signatureData">Данные подписи</param>
    /// <param name="metadata">Метаданные подписи</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO обновленной подписи</returns>
    Task<SignatureDto> SignAsync(Guid signatureId, string signatureData, string? metadata = null, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Подписывает документ внешней подписью по токену асинхронно
    /// </summary>
    /// <param name="signingToken">Токен подписания</param>
    /// <param name="signatureData">Данные подписи</param>
    /// <param name="metadata">Метаданные подписи</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO обновленной подписи</returns>
    Task<SignatureDto> SignByTokenAsync(string signingToken, string signatureData, string? metadata = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Отклоняет подписание асинхронно
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    /// <param name="reason">Причина отклонения</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO обновленной подписи</returns>
    Task<SignatureDto> RejectAsync(Guid signatureId, string reason, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подпись по идентификатору асинхронно
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>DTO подписи или null, если не найдена</returns>
    Task<SignatureDto?> GetByIdAsync(Guid signatureId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подписи документа асинхронно
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO подписей документа</returns>
    Task<IEnumerable<SignatureDto>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает подписи пользователя асинхронно
    /// </summary>
    /// <param name="userId">Идентификатор пользователя</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Коллекция DTO подписей пользователя</returns>
    Task<IEnumerable<SignatureDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Валидирует подпись асинхронно
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Результат валидации подписи</returns>
    Task<bool> ValidateSignatureAsync(Guid signatureId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет статус просроченных подписей асинхронно
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    Task UpdateExpiredSignaturesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Генерирует ссылку для подписания документа внешним пользователем асинхронно
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Ссылка для подписания</returns>
    Task<string> GenerateSigningLinkAsync(Guid signatureId, CancellationToken cancellationToken = default);
}