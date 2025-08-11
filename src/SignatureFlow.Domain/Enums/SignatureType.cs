namespace SignatureFlow.Domain.Enums;

/// <summary>
/// Тип электронной подписи согласно стандартам eIDAS
/// </summary>
public enum SignatureType
{
    /// <summary>
    /// Простая электронная подпись (Simple Electronic Signature)
    /// </summary>
    SimpleElectronic = 0,

    /// <summary>
    /// Неквалифицированная электронная подпись (Unqualified Electronic Signature)
    /// </summary>
    UnqualifiedElectronic = 1,

    /// <summary>
    /// Квалифицированная электронная подпись (Qualified Electronic Signature)
    /// </summary>
    QualifiedElectronic = 2
}