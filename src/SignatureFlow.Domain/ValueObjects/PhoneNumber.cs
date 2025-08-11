using System.Text.RegularExpressions;

namespace SignatureFlow.Domain.ValueObjects;

/// <summary>
/// Объект-значение для представления номера телефона
/// </summary>
public sealed record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(
        @"^\+?[1-9]\d{1,14}$",
        RegexOptions.Compiled);

    /// <summary>
    /// Значение номера телефона
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Создает новый экземпляр номера телефона
    /// </summary>
    /// <param name="value">Строковое представление номера телефона</param>
    /// <exception cref="ArgumentException">Выбрасывается при невалидном номере телефона</exception>
    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Номер телефона не может быть пустым", nameof(value));

        var cleanValue = value.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

        if (!PhoneRegex.IsMatch(cleanValue))
            throw new ArgumentException("Невалидный формат номера телефона", nameof(value));

        Value = cleanValue;
    }

    public static implicit operator string(PhoneNumber phone) => phone.Value;
    public static explicit operator PhoneNumber(string phone) => new(phone);

    public override string ToString() => Value;
}