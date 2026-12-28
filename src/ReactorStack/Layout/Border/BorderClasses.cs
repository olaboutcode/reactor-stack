using System.Globalization;

using ReactorStack.Primitives;

namespace ReactorStack.Layout.Border;

/// <summary>
/// Tailwind class strings for <see cref="Border"/>. The stroke reads the theme border, and the default radius reads <c>--radius</c>.
/// </summary>
internal static class BorderClasses
{
    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        LayoutSpacing padding,
        string? stroke,
        double thickness,
        string? shape,
        string? extra)
    {
        var width = Thickness(thickness);
        var paint = Paint(stroke);
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "box-border",
            "overflow-hidden",
            width == 1 ? "border" : null,
            paint is null ? "border-[hsl(var(--border))]" : null,
            Shape(shape),
            Pad(padding),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Style(string? stroke, double thickness)
    {
        var width = Thickness(thickness);
        var paint = Paint(stroke);
        var colorStyle = paint is null ? null : $"border-color: {paint};";
        var widthStyle = width == 1 ? null : $"border-width: {Number(width)}px;";
        return colorStyle is null ? widthStyle : widthStyle is null ? colorStyle : $"{colorStyle} {widthStyle}";
    }

    private static double Thickness(double thickness) =>
        double.IsFinite(thickness) && thickness >= 0
            ? thickness
            : throw new ArgumentOutOfRangeException(nameof(thickness), thickness, "Stroke thickness cannot be negative.");

    private static string? Paint(string? stroke)
    {
        if (string.IsNullOrWhiteSpace(stroke))
        {
            return null;
        }

        var value = stroke.Trim();
        foreach (var character in value)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ' ' or '#' or '(' or ')' or ',' or '.' or '%' or '/' or '-' or '_')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(nameof(stroke), stroke, "Stroke is not a CSS color.");
        }

        return value;
    }

    private static string Shape(string? shape) =>
        string.IsNullOrWhiteSpace(shape) ? "rounded-[var(--radius)]" : Lengths(shape);

    private static string Lengths(string lengths)
    {
        var parts = lengths.Contains(',')
            ? lengths.Split(',')
            : lengths.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var trimmed = new string[parts.Length];
        for (var index = 0; index < parts.Length; index++)
        {
            trimmed[index] = parts[index].Trim();
            if (trimmed[index].Length == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lengths), lengths, "Stroke shape needs one length or four lengths.");
            }
        }

        return trimmed.Length switch
        {
            1 => $"rounded-[{Length(trimmed[0])}]",
            4 => $"rounded-tl-[{Length(trimmed[0])}] rounded-tr-[{Length(trimmed[1])}] rounded-bl-[{Length(trimmed[2])}] rounded-br-[{Length(trimmed[3])}]",
            _ => throw new ArgumentOutOfRangeException(nameof(lengths), lengths, "Stroke shape needs one length or four lengths."),
        };
    }

    private static string Length(string token) =>
        double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var pixels)
            ? pixels >= 0 && double.IsFinite(pixels)
                ? $"{Number(pixels)}px"
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Stroke shape is not a CSS length.")
            : IsCssLength(token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Stroke shape is not a CSS length.");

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
