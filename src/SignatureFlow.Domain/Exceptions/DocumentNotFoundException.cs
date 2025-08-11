namespace SignatureFlow.Domain.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при отсутствии документа
/// </summary>
public class DocumentNotFoundException : DomainException
{
    /// <summary>
    /// Создает новый экземпляр исключения отсутствия документа
    /// </summary>
    /// <param name="documentId">Идентификатор документа</param>
    public DocumentNotFoundException(Guid documentId) 
        : base($"Документ с идентификатором '{documentId}' не найден")
    {
        DocumentId = documentId;
    }

    /// <summary>
    /// Идентификатор документа, который не был найден
    /// </summary>
    public Guid DocumentId { get; }
}