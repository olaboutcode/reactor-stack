using ReactorStack.Primitives;

namespace ReactorStack.Controls.CheckBox;

/// <summary>
/// Tailwind class strings for <see cref="CheckBox"/>. The box reads the theme primary color.
/// </summary>
internal static class CheckBoxClasses
{
    public const string Input =
        "h-4 w-4 shrink-0 accent-[hsl(var(--primary))] disabled:cursor-not-allowed focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, bool isEnabled, string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "inline-flex",
            "items-center",
            "gap-[var(--spacing-sm)]",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            isEnabled ? "cursor-pointer" : "cursor-not-allowed opacity-50",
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
