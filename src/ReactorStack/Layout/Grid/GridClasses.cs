namespace ReactorStack.Layout.Grid;

/// <summary>
/// Tailwind class strings for <see cref="Grid"/>. Gaps read the theme spacing variables.
/// </summary>
internal static class GridClasses
{
    public static string Build(int columns, GridSpacing rowSpacing, GridSpacing columnSpacing, string? extra)
    {
        if (columns < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns must be at least 1.");
        }

        string?[] parts =
        [
            "grid",
            $"grid-cols-[repeat({columns},minmax(0,1fr))]",
            Gap("y", rowSpacing),
            Gap("x", columnSpacing),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static string? Gap(string axis, GridSpacing spacing) => spacing switch
    {
        GridSpacing.None => null,
        GridSpacing.Xs => $"gap-{axis}-[var(--spacing-xs)]",
        GridSpacing.Sm => $"gap-{axis}-[var(--spacing-sm)]",
        GridSpacing.Md => $"gap-{axis}-[var(--spacing-md)]",
        GridSpacing.Lg => $"gap-{axis}-[var(--spacing-lg)]",
        GridSpacing.Xl => $"gap-{axis}-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Spacing is not a theme step."),
    };
}
