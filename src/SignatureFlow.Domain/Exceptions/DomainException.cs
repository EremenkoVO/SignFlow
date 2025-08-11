namespace SignatureFlow.Domain.Exceptions;

/// <summary>
/// Базовое исключение домена
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// Создает новый экземпляр доменного исключения
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    protected DomainException(string message) : base(message)
    {
    }

    /// <summary>
    /// Создает новый экземпляр доменного исключения с внутренним исключением
    /// </summary>
    /// <param name="message">Сообщение об ошибке</param>
    /// <param name="innerException">Внутреннее исключение</param>
    protected DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}