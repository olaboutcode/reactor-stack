using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.Picker;

/// <summary>
/// Tailwind class strings and option values for <see cref="Picker"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class PickerClasses
{
    /// <summary>
    /// Option value for no selection. <see cref="Picker.SelectedIndex"/> is -1.
    /// </summary>
    public const string None = "-1";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "block",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "px-[var(--spacing-md)]",
            "py-[var(--spacing-sm)]",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static IReadOnlyList<string> Items(IReadOnlyList<string>? items) =>
        items ?? [];

    public static string Title(string? title) =>
        string.IsNullOrWhiteSpace(title) ? string.Empty : title.Trim();

    public static bool Prompt(int selectedIndex) => selectedIndex < 0;

    public static string Value(int selectedIndex, int count) =>
        selectedIndex >= -1 && selectedIndex < count
            ? selectedIndex.ToString(CultureInfo.InvariantCulture)
            : throw new ArgumentOutOfRangeException(nameof(selectedIndex), selectedIndex, "Selected index is -1 or an item.");

    public static int? Next(object? value, int current, int count)
    {
        var index = value switch
        {
            int number => number,
            string text when int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) => parsed,
            _ => int.MinValue,
        };
        return index >= 0 && index < count && index != current ? index : null;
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
