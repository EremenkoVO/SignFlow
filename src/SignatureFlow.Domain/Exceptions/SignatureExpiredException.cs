namespace SignatureFlow.Domain.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при истечении срока подписи
/// </summary>
public class SignatureExpiredException : DomainException
{
    /// <summary>
    /// Создает новый экземпляр исключения истечения срока подписи
    /// </summary>
    /// <param name="signatureId">Идентификатор подписи</param>
    public SignatureExpiredException(Guid signatureId) 
        : base($"Срок действия подписи с идентификатором '{signatureId}' истек")
    {
        SignatureId = signatureId;
    }

    /// <summary>
    /// Идентификатор подписи, срок которой истек
    /// </summary>
    public Guid SignatureId { get; }
}