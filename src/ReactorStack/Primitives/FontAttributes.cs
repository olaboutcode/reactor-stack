namespace ReactorStack.Primitives;

/// <summary>
/// Weight and slant of text. Combine <see cref="Bold"/> and <see cref="Italic"/>.
/// </summary>
[Flags]
public enum FontAttributes
{
    /// <summary>
    /// Normal weight and normal style.
    /// </summary>
    None = 0,

    /// <summary>
    /// Bold weight.
    /// </summary>
    Bold = 1,

    /// <summary>
    /// Italic style.
    /// </summary>
    Italic = 2,
}
