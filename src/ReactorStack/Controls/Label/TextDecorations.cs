namespace ReactorStack.Controls.Label;

/// <summary>
/// Lines drawn on text. Combine <see cref="Underline"/> and <see cref="Strikethrough"/>.
/// </summary>
[Flags]
public enum TextDecorations
{
    /// <summary>
    /// No line.
    /// </summary>
    None = 0,

    /// <summary>
    /// A line under the text.
    /// </summary>
    Underline = 1,

    /// <summary>
    /// A line through the text.
    /// </summary>
    Strikethrough = 2,
}
