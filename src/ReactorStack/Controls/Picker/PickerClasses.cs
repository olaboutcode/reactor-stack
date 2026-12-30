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

    public const string Mark = "inline-flex h-4 w-4 shrink-0 items-center justify-center text-[hsl(var(--primary))]";

    public const string Sizer = "invisible col-start-1 row-start-1 whitespace-nowrap";

    public const string List = "flex w-full flex-col gap-[var(--spacing-xs)]";

    public static string Trigger(bool sized = false)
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
            sized ? null : "text-sm",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Row(bool active)
    {
        string?[] parts =
        [
            "flex",
            "w-full",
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

    /// <summary>
    /// Class for the closed field's text grid. A set horizontal alignment lets that grid fill the button.
    /// </summary>
    public static string Grid(bool spread) => spread ? "grid min-w-0 flex-1 grid-cols-1" : "grid min-w-0";

    /// <summary>
    /// Color of the empty prompt. A selected value ignores it. Whitespace leaves the prompt muted.
    /// </summary>
    public static string? PromptColor(string? color, bool prompt)
    {
        var ink = TextStyle.Color(color, nameof(color), "Title color is not a CSS color.");
        return prompt && ink is not null ? $"color: {ink};" : null;
    }

    public static string Ink(bool prompt, bool colored = false)
    {
        return prompt
            ? "col-start-1 row-start-1 truncate text-[hsl(var(--muted-foreground))]"
            : colored
                ? "col-start-1 row-start-1 truncate"
                : "col-start-1 row-start-1 truncate text-[hsl(var(--foreground))]";
    }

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
}
