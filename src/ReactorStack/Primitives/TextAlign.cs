namespace ReactorStack.Primitives;

/// <summary>
/// Inline style for horizontal and vertical text alignment. Unset writes nothing.
/// </summary>
internal static class TextAlign
{
    /// <summary>
    /// Text alignment for a block or a multi-line field. Vertical alignment uses align-content.
    /// </summary>
    public static string? Block(TextAlignment? horizontal, TextAlignment? vertical)
    {
        string?[] parts =
        [
            Place("text-align", horizontal),
            Place("align-content", vertical),
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
    }

    /// <summary>
    /// Text alignment for a single-line field. Vertical alignment pins one line inside a fixed height.
    /// The field border is 1px and the block padding is --spacing-sm. Without a height the calc is dropped.
    /// </summary>
    public static string? Field(TextAlignment? horizontal, TextAlignment? vertical, string? height)
    {
        string?[] parts =
        [
            Place("text-align", horizontal),
            Edge(vertical, height),
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
    }

    public static string? Horizontal(TextAlignment? alignment) => Place("text-align", alignment);

    public static string? Vertical(TextAlignment? alignment) => Place("align-self", alignment);

    private static string? Edge(TextAlignment? vertical, string? height)
    {
        var box = Box(height);
        return vertical switch
        {
            null => null,
            TextAlignment.Start => Frame.Join(
                box,
                "padding-bottom: calc(var(--text-height) - var(--spacing-sm) - 1lh - 2px);"),
            TextAlignment.End => Frame.Join(
                box,
                "padding-top: calc(var(--text-height) - var(--spacing-sm) - 1lh - 2px);"),
            TextAlignment.Center => Frame.Join(
                box,
                "padding-top: calc((var(--text-height) - 1lh - 2px) / 2); padding-bottom: calc((var(--text-height) - 1lh - 2px) / 2);"),
            _ => throw new ArgumentOutOfRangeException(
                nameof(vertical),
                vertical,
                "Text alignment is start, center, or end."),
        };
    }

    private static string? Box(string? height) =>
        string.IsNullOrWhiteSpace(height) ? null : $"--text-height: {height.Trim()};";

    private static string? Place(string property, TextAlignment? alignment)
    {
        return alignment switch
        {
            null => null,
            TextAlignment.Start => $"{property}: start;",
            TextAlignment.Center => $"{property}: center;",
            TextAlignment.End => $"{property}: end;",
            _ => throw new ArgumentOutOfRangeException(
                nameof(alignment),
                alignment,
                "Text alignment is start, center, or end."),
        };
    }
}
