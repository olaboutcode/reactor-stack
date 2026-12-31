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
        string? columns,
        GridSpacing rowSpacing,
        GridSpacing columnSpacing,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        string? rows = null,
        LayoutSpacing padding = LayoutSpacing.None)
    {
        string?[] parts =
        [
            "grid",
            Columns(columns),
            Rows(rows),
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            ClassList.Gap("y", rowSpacing),
            ClassList.Gap("x", columnSpacing),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }

    private static string Columns(string? definitions) =>
        string.IsNullOrWhiteSpace(definitions)
            ? "grid-cols-[repeat(1,minmax(0,1fr))]"
            : $"grid-cols-[{Template(definitions)}]";

    private static string? Rows(string? definitions) =>
        string.IsNullOrWhiteSpace(definitions) ? null : $"grid-rows-[{Template(definitions)}]";

    private static string Template(string definitions)
    {
        var tokens = definitions.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (tokens.Length == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(definitions), definitions, "A grid definition cannot be empty.");
        }

        var tracks = new string[tokens.Length];
        for (var index = 0; index < tokens.Length; index++)
        {
            tracks[index] = Track(tokens[index]);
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
}
