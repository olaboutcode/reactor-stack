using ReactorStack.Primitives;

namespace ReactorStack.Controls.Switch;

/// <summary>
/// Tailwind class strings for <see cref="Switch"/>. The track reads the theme primary color when on.
/// </summary>
internal static class SwitchClasses
{
    public const string Role = "switch";

    public const string Well = "relative inline-flex shrink-0";

    public const string Input = "peer sr-only";

    public const string Track =
        "h-6 w-11 shrink-0 rounded-full bg-[hsl(var(--muted))] transition-colors peer-checked:bg-[hsl(var(--primary))] peer-focus-visible:outline-2 peer-focus-visible:outline-offset-2 peer-focus-visible:outline-[hsl(var(--primary))]";

    public const string Thumb =
        "pointer-events-none absolute left-0.5 top-0.5 h-5 w-5 rounded-full border border-[hsl(var(--border))] bg-[hsl(var(--background))] transition-transform peer-checked:translate-x-5";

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
