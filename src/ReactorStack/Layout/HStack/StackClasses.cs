namespace ReactorStack.Layout.HStack;

/// <summary>
/// Tailwind class strings for <see cref="HStack"/>. Gap and padding read the theme spacing variables.
/// </summary>
internal static class StackClasses
{
    public static string Row(StackSpacing spacing, StackAlignment alignment, StackSpacing padding, string? extra)
    {
        string?[] parts =
        [
            "flex",
            "flex-row",
            Gap(spacing),
            Align(alignment),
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

    private static string? Pad(StackSpacing spacing) => spacing switch
    {
        StackSpacing.None => null,
        StackSpacing.Xs => "p-[var(--spacing-xs)]",
        StackSpacing.Sm => "p-[var(--spacing-sm)]",
        StackSpacing.Md => "p-[var(--spacing-md)]",
        StackSpacing.Lg => "p-[var(--spacing-lg)]",
        StackSpacing.Xl => "p-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Padding is not a theme step."),
    };

    private static string Align(StackAlignment alignment) => alignment switch
    {
        StackAlignment.Start => "items-start",
        StackAlignment.Center => "items-center",
        StackAlignment.End => "items-end",
        StackAlignment.Stretch => "items-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "Alignment is not a stack alignment."),
    };
}
