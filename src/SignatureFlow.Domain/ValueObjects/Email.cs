using System.Text.RegularExpressions;

namespace SignatureFlow.Domain.ValueObjects;

/// <summary>
/// Объект-значение для представления email адреса
/// </summary>
public sealed record Email
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Значение email адреса
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Создает новый экземпляр email адреса
    /// </summary>
    /// <param name="value">Строковое представление email адреса</param>
    /// <exception cref="ArgumentException">Выбрасывается при невалидном email адресе</exception>
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email адрес не может быть пустым", nameof(value));

        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException("Невалидный формат email адреса", nameof(value));

        Value = value.ToLowerInvariant();
    }

    public static implicit operator string(Email email) => email.Value;
    public static explicit operator Email(string email) => new(email);

    public override string ToString() => Value;
}