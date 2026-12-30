using ReactorStack.Primitives;

namespace ReactorStack.Controls.RadioButton;

/// <summary>
/// Tailwind class strings for <see cref="RadioButton"/>. The button reads the theme primary color.
/// </summary>
internal static class RadioButtonClasses
{
    public const string Input =
        "h-4 w-4 shrink-0 accent-[hsl(var(--primary))] disabled:cursor-not-allowed focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]";

    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        bool isEnabled,
        string? extra,
        bool sized = false,
        bool colored = false)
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
            sized ? null : "text-sm",
            colored ? null : "text-[hsl(var(--foreground))]",
            isEnabled ? "cursor-pointer" : "cursor-not-allowed opacity-50",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Name(string? groupName) =>
        string.IsNullOrWhiteSpace(groupName) ? null : groupName.Trim();

    public static string? Option(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static bool Next(object? value) => value is bool flag ? flag : true;

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
