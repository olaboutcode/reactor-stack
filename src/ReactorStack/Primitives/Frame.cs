namespace ReactorStack.Primitives;

/// <summary>
/// Inline style for grid placement and a requested size.
/// </summary>
internal static class Frame
{
    public static string? Placement(int? column, int? row, int columnSpan, int rowSpan)
    {
        var columnStyle = Axis("grid-column", column, columnSpan, nameof(column), nameof(columnSpan));
        var rowStyle = Axis("grid-row", row, rowSpan, nameof(row), nameof(rowSpan));
        return Join(columnStyle, rowStyle);
    }

    public static string? Size(string? width, string? height) =>
        Join(Length("width", width), Length("height", height));

    public static string? Join(string? first, string? second) =>
        first is null ? second : second is null ? first : $"{first} {second}";

    private static string? Length(string property, string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : $"{property}: {value.Trim()};";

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
}
