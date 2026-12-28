namespace ReactorStack.Layout.Grid;

/// <summary>
/// Tailwind class strings for <see cref="Grid"/>. Gaps read the theme spacing variables.
/// </summary>
internal static class GridClasses
{
    public static string Build(
        int columns,
        GridSpacing rowSpacing,
        GridSpacing columnSpacing,
        GridAlignment horizontal,
        GridAlignment vertical,
        string? extra)
    {
        if (columns < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns must be at least 1.");
        }

        string?[] parts =
        [
            "grid",
            $"grid-cols-[repeat({columns},minmax(0,1fr))]",
            Align("justify-self", horizontal),
            Align("self", vertical),
            Gap("y", rowSpacing),
            Gap("x", columnSpacing),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// CSS placement for one cell. Indexes are zero-based, matching Maui Grid. A null index flows with the other children.
    /// </summary>
    public static string? CellStyle(int? column, int? row, int columnSpan, int rowSpan)
    {
        var columnStyle = Axis("grid-column", column, columnSpan, nameof(column), nameof(columnSpan));
        var rowStyle = Axis("grid-row", row, rowSpan, nameof(row), nameof(rowSpan));
        return columnStyle is null ? rowStyle : rowStyle is null ? columnStyle : $"{columnStyle} {rowStyle}";
    }

    private static string? Axis(string property, int? index, int span, string indexName, string spanName)
    {
        if (index is < 0)
        {
            throw new ArgumentOutOfRangeException(indexName, index, "Index cannot be negative.");
        }

        if (span < 1)
        {
            throw new ArgumentOutOfRangeException(spanName, span, "Span must be at least 1.");
        }

        if (index is null)
        {
            return span == 1 ? null : $"{property}: span {span};";
        }

        var start = index.Value + 1;
        return span == 1 ? $"{property}: {start};" : $"{property}: {start} / span {span};";
    }

    private static string Align(string kind, GridAlignment alignment) => alignment switch
    {
        GridAlignment.Start => $"{kind}-start",
        GridAlignment.Center => $"{kind}-center",
        GridAlignment.End => $"{kind}-end",
        GridAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, "Alignment is not a grid alignment."),
    };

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
