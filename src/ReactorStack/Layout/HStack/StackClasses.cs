using ReactorStack.Primitives;

namespace ReactorStack.Layout.HStack;

/// <summary>
/// Tailwind class strings for <see cref="HStack"/>. Gap and padding read the theme spacing variables.
/// </summary>
internal static class StackClasses
{
    public static string Row(
        StackSpacing spacing,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        LayoutSpacing padding,
        string? extra)
    {
        string?[] parts =
        [
            "grid",
            "grid-flow-col",
            "grid-rows-1",
            Place("justify-self", horizontal),
            Place("self", vertical),
            Gap(spacing),
            Pad(padding),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static string? Gap(StackSpacing spacing) => spacing switch
    {
        StackSpacing.None => null,
        StackSpacing.Xs => "gap-[var(--spacing-xs)]",
        StackSpacing.Sm => "gap-[var(--spacing-sm)]",
        StackSpacing.Md => "gap-[var(--spacing-md)]",
        StackSpacing.Lg => "gap-[var(--spacing-lg)]",
        StackSpacing.Xl => "gap-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Spacing is not a theme step."),
    };

    private static string? Pad(LayoutSpacing spacing) => spacing switch
    {
        LayoutSpacing.None => null,
        LayoutSpacing.Xs => "p-[var(--spacing-xs)]",
        LayoutSpacing.Sm => "p-[var(--spacing-sm)]",
        LayoutSpacing.Md => "p-[var(--spacing-md)]",
        LayoutSpacing.Lg => "p-[var(--spacing-lg)]",
        LayoutSpacing.Xl => "p-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Padding is not a theme step."),
    };

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
