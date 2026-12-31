using ReactorStack.Primitives;

namespace ReactorStack.Controls.CheckBox;

/// <summary>
/// Tailwind class strings for <see cref="CheckBox"/>. The box is 1.125rem. Checked, it is primary with a check.
/// </summary>
internal static class CheckBoxClasses
{
    public const string Well = "relative inline-flex shrink-0";

    public const string Input = "peer sr-only";

    public const string Box =
        "inline-grid h-[1.125rem] w-[1.125rem] shrink-0 place-items-center rounded-[calc(var(--radius)-0.25rem)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] text-transparent transition-colors peer-checked:border-[hsl(var(--primary))] peer-checked:bg-[hsl(var(--primary))] peer-checked:text-[hsl(var(--primary-foreground))] peer-focus-visible:outline-2 peer-focus-visible:outline-offset-2 peer-focus-visible:outline-[hsl(var(--primary))]";

    public const string Mark = "h-3 w-3";

    public static string Square(string? color)
    {
        var paint = TextStyle.Color(color, nameof(color), "Color is not a CSS color.");
        return paint is null
            ? Box
            : Box.Replace(
                "peer-checked:border-[hsl(var(--primary))] peer-checked:bg-[hsl(var(--primary))]",
                "peer-checked:border-[var(--check)] peer-checked:bg-[var(--check)]",
                StringComparison.Ordinal);
    }

    public static string? Paint(string? frame, string? color)
    {
        var paint = TextStyle.Color(color, nameof(color), "Color is not a CSS color.");
        return Frame.Join(frame, paint is null ? null : $"--check: {paint};");
    }

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, bool isEnabled, string? extra)
    {
        string?[] parts =
        [
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "inline-flex",
            "items-center",
            "gap-[var(--spacing-sm)]",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            isEnabled ? "cursor-pointer" : "cursor-not-allowed opacity-50",
        ];
        return ClassList.Join(extra, parts);
    }
}
