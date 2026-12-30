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

    public const string Backdrop = "fixed inset-0 z-40";

    public const string Mark = "inline-flex h-4 w-4 shrink-0 items-center justify-center text-[hsl(var(--primary))]";

    public const string Sizer = "invisible col-start-1 row-start-1 whitespace-nowrap";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra, bool open)
    {
        string?[] parts =
        [
            "relative",
            "isolate",
            open ? "z-50" : null,
            Place("justify-self", horizontal),
            Place("self", vertical),
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Trigger()
    {
        string?[] parts =
        [
            "relative",
            "z-50",
            "inline-flex",
            "h-full",
            "w-full",
            "items-center",
            "justify-between",
            "gap-[var(--spacing-sm)]",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "px-[var(--spacing-md)]",
            "py-[var(--spacing-sm)]",
            "text-left",
            "text-sm",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
        ];
        return string.Join(' ', parts);
    }

    public static string Menu(bool above, bool shown, LayoutAlignment align)
    {
        string?[] parts =
        [
            "absolute",
            align == LayoutAlignment.End ? "right-0" : "left-0",
            above ? "bottom-full" : "top-full",
            "z-50",
            above ? "mb-1" : "mt-1",
            "flex",
            "w-max",
            "min-w-full",
            "max-w-[calc(100vw-2rem)]",
            "flex-col",
            "gap-[var(--spacing-xs)]",
            "overflow-y-auto",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "p-[var(--spacing-xs)]",
            shown ? null : "invisible",
            shown ? null : "pointer-events-none",
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static bool OpensUp(double top, double bottom, double menuHeight, double viewportHeight)
    {
        var below = viewportHeight - bottom;
        return menuHeight > below && top > below;
    }

    public static double Limit(double top, double bottom, double viewportHeight, bool above)
    {
        var room = above ? top : viewportHeight - bottom;
        return Math.Max(0, room - 8);
    }

    public static string? LimitStyle(double limit) => limit > 0 ? $"max-height: {limit.ToString(CultureInfo.InvariantCulture)}px" : null;

    public static string Row(bool active)
    {
        string?[] parts =
        [
            "flex",
            "items-center",
            "gap-[var(--spacing-sm)]",
            "rounded-[var(--radius)]",
            "px-[var(--spacing-sm)]",
            "py-[var(--spacing-xs)]",
            "text-left",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            "hover:bg-[hsl(var(--muted))]",
            "focus-visible:bg-[hsl(var(--muted))]",
            "focus-visible:outline-none",
            active ? "bg-[hsl(var(--muted))]" : null,
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Ink(bool prompt) => prompt ? "col-start-1 row-start-1 truncate text-[hsl(var(--muted-foreground))]" : "col-start-1 row-start-1 truncate text-[hsl(var(--foreground))]";

    public static string Chevron(bool open) =>
        open
            ? "h-4 w-4 shrink-0 rotate-180 text-[hsl(var(--muted-foreground))]"
            : "h-4 w-4 shrink-0 text-[hsl(var(--muted-foreground))]";

    public static IReadOnlyList<string> Items(IReadOnlyList<string>? items) =>
        items ?? [];

    public static string Title(string? title) =>
        string.IsNullOrWhiteSpace(title) ? string.Empty : title.Trim();

    public static string Text(int selectedIndex, IReadOnlyList<string> items, string? title)
    {
        _ = Value(selectedIndex, items.Count);
        return selectedIndex < 0 ? Title(title) : items[selectedIndex];
    }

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

    public static int Move(int highlight, int count, int step)
    {
        if (count < 1)
        {
            return -1;
        }

        var start = highlight < 0 ? (step < 0 ? count - 1 : 0) : highlight + step;
        return Math.Clamp(start, 0, count - 1);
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
