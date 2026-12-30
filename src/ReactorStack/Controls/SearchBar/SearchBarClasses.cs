using ReactorStack.Primitives;

namespace ReactorStack.Controls.SearchBar;

/// <summary>
/// Tailwind class strings for <see cref="SearchBar"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class SearchBarClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        bool sized = false,
        bool colored = false,
        bool hinted = false)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : null,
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

    public static int? Limit(int maxLength) =>
        maxLength >= 0
            ? maxLength == int.MaxValue ? null : maxLength
            : throw new ArgumentOutOfRangeException(nameof(maxLength), maxLength, "Max length cannot be negative.");

    public static string Clamp(string text, int maxLength)
    {
        var limit = Limit(maxLength);
        return limit is int max && text.Length > max ? text[..max] : text;
    }

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
