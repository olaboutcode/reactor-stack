using ReactorStack.Primitives;

namespace ReactorStack.Controls.Button;

/// <summary>
/// Tailwind class strings for <see cref="Button"/>. The theme primary color paints the button.
/// </summary>
internal static class ButtonClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        bool sized = false,
        bool colored = false,
        LayoutSpacing? padding = null)
    {
        var inset = Chrome.Inset(padding);
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "inline-flex",
            "items-center",
            "justify-center",
            "rounded-[var(--radius)]",
            "bg-[hsl(var(--primary))]",
            inset is null ? "px-[var(--spacing-md)]" : null,
            inset is null ? "py-[var(--spacing-sm)]" : null,
            inset,
            sized ? null : "text-sm",
            "font-medium",
            colored ? null : "text-[hsl(var(--primary-foreground))]",
            "hover:opacity-90",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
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
