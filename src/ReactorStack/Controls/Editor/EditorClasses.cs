using ReactorStack.Primitives;

namespace ReactorStack.Controls.Editor;

/// <summary>
/// Tailwind class strings for <see cref="Editor"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class EditorClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        EditorAutoSize autoSize,
        string? extra,
        bool sized = false,
        bool colored = false,
        bool hinted = false)
    {
        var grows = Checked(autoSize) == EditorAutoSize.TextChanges;
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "block",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : null,
            grows ? "min-h-10" : "min-h-24",
            grows ? "resize-none" : "resize-y",
            grows ? "overflow-hidden" : "overflow-auto",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "px-[var(--spacing-md)]",
            "py-[var(--spacing-sm)]",
            sized ? null : "text-sm",
            colored ? null : "text-[hsl(var(--foreground))]",
            hinted ? TextStyle.PlaceholderClass : TextStyle.MutedPlaceholderClass,
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            "read-only:bg-[hsl(var(--muted))]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Style(EditorAutoSize autoSize, string? height) =>
        Checked(autoSize) == EditorAutoSize.TextChanges && string.IsNullOrWhiteSpace(height)
            ? "field-sizing: content;"
            : null;

    public static int? Rows(EditorAutoSize autoSize, string? text) =>
        Checked(autoSize) == EditorAutoSize.TextChanges ? Lines(text) : null;

    public static int? Limit(int maxLength) =>
        maxLength >= 0
            ? maxLength == int.MaxValue ? null : maxLength
            : throw new ArgumentOutOfRangeException(nameof(maxLength), maxLength, "Max length cannot be negative.");

    public static string Clamp(string text, int maxLength)
    {
        var limit = Limit(maxLength);
        return limit is int max && text.Length > max ? text[..max] : text;
    }

    private static int Lines(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 1;
        }

        var lines = 1;
        foreach (var character in text)
        {
            if (character == '\n')
            {
                lines++;
            }
        }

        return lines;
    }

    private static EditorAutoSize Checked(EditorAutoSize autoSize) =>
        autoSize is EditorAutoSize.Disabled or EditorAutoSize.TextChanges
            ? autoSize
            : throw new ArgumentOutOfRangeException(nameof(autoSize), autoSize, "Auto size is not an editor auto size.");

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
