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
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            "box-border",
            "overflow-hidden",
            width == 1 ? "border" : null,
            paint is null ? "border-[hsl(var(--border))]" : null,
            Shape(shape),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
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

    private static string? Paint(string? stroke) =>
        CssValue.Color(stroke, nameof(stroke), "Stroke is not a CSS color.");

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
            : CssValue.IsLength(token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Stroke shape is not a CSS length.");

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }
}
