using System.Globalization;

using ReactorStack.Primitives;

namespace ReactorStack.Layout.Grid;

/// <summary>
/// Tailwind class strings for <see cref="Grid"/>. Gaps and padding read the theme spacing variables.
/// Column and row definitions use the Maui shorthand: <c>*</c>, <c>2*</c>, <c>Auto</c>, or a length.
/// </summary>
internal static class GridClasses
{
    public static string Build(
        int columns,
        GridSpacing rowSpacing,
        GridSpacing columnSpacing,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        string? columnDefinitions = null,
        string? rowDefinitions = null,
        GridSpacing padding = GridSpacing.None)
    {
        string?[] parts =
        [
            "grid",
            Columns(columns, columnDefinitions),
            Rows(rowDefinitions),
            Align("justify-self", horizontal),
            Align("self", vertical),
            Gap("y", rowSpacing),
            Gap("x", columnSpacing),
            Pad(padding),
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

    private static string Columns(int columns, string? definitions) =>
        string.IsNullOrWhiteSpace(definitions)
            ? EqualColumns(columns)
            : $"grid-cols-[{Template(definitions)}]";

    private static string? Rows(string? definitions) =>
        string.IsNullOrWhiteSpace(definitions) ? null : $"grid-rows-[{Template(definitions)}]";

    private static string EqualColumns(int columns) =>
        columns < 1
            ? throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns must be at least 1.")
            : $"grid-cols-[repeat({columns},minmax(0,1fr))]";

    private static string Template(string definitions)
    {
        var tokens = definitions.Split(',');
        var tracks = new string[tokens.Length];
        for (var index = 0; index < tokens.Length; index++)
        {
            var token = tokens[index].Trim();
            tracks[index] = token.Length == 0
                ? throw new ArgumentOutOfRangeException(nameof(definitions), definitions, "A grid definition cannot be empty.")
                : Track(token);
        }

        return string.Join('_', tracks);
    }

    private static string Track(string token)
    {
        if (token.Equals("auto", StringComparison.OrdinalIgnoreCase))
        {
            return "auto";
        }

        if (token[^1] == '*')
        {
            var weight = token.Length == 1 ? "1" : token[..^1].Trim();
            return Star(token, weight);
        }

        return double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var pixels)
            ? Pixels(token, pixels)
            : IsCssLength(token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Definition is not a grid length.");
    }

    private static string Star(string token, string weight) =>
        double.TryParse(weight, NumberStyles.Float, CultureInfo.InvariantCulture, out var stars) && stars >= 0 && double.IsFinite(stars)
            ? $"minmax(0,{Number(stars)}fr)"
            : throw new ArgumentOutOfRangeException(nameof(token), token, "Definition is not a grid length.");

    private static string Pixels(string token, double pixels) =>
        pixels >= 0 && double.IsFinite(pixels)
            ? $"{Number(pixels)}px"
            : throw new ArgumentOutOfRangeException(nameof(token), token, "Definition is not a grid length.");

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }

    private static bool IsCssLength(string value)
    {
        if (value.StartsWith("var(--", StringComparison.Ordinal) && value.EndsWith(')') && value.Length > "var(--)".Length)
        {
            var name = value["var(--".Length..^1];
            return name.Length > 0 && name.All(static character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_');
        }

        var index = 0;
        var sawDigit = false;
        var sawDot = false;
        while (index < value.Length && (char.IsAsciiDigit(value[index]) || value[index] == '.'))
        {
            if (value[index] == '.')
            {
                if (sawDot)
                {
                    return false;
                }

                sawDot = true;
            }
            else
            {
                sawDigit = true;
            }

            index++;
        }

        if (!sawDigit || index == value.Length || value[index - 1] == '.')
        {
            return false;
        }

        var unit = value[index..];
        return unit is "px" or "rem" or "em" or "%" or "ch" or "ex" or "vw" or "vh" or "vmin" or "vmax"
            or "svh" or "dvh" or "lvh" or "svw" or "dvw" or "lvw" or "cqw" or "cqh";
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

    private static string Align(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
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

    private static string? Pad(GridSpacing spacing) => spacing switch
    {
        GridSpacing.None => null,
        GridSpacing.Xs => "p-[var(--spacing-xs)]",
        GridSpacing.Sm => "p-[var(--spacing-sm)]",
        GridSpacing.Md => "p-[var(--spacing-md)]",
        GridSpacing.Lg => "p-[var(--spacing-lg)]",
        GridSpacing.Xl => "p-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Padding is not a theme step."),
    };
}
