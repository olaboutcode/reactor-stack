using System.Globalization;

using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Controls.BoxView;

/// <summary>
/// Tailwind class strings and the size style for <see cref="BoxView"/>. Color and radius read the theme variables.
/// </summary>
internal static class BoxClasses
{
    public const string DefaultSize = "40px";

    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        BoxColor color,
        RadiusScale radius,
        string? width,
        string? height,
        string? extra,
        string? fill = null,
        string? cornerRadius = null)
    {
        var paint = Paint(fill);
        string?[] parts =
        [
            Place("justify-self", horizontal, width),
            Place("self", vertical, height),
            "flex",
            "items-center",
            "justify-center",
            paint is null ? Color(color) : null,
            Corner(radius, cornerRadius),
            "text-sm",
            "font-medium",
        ];
        return ClassList.Join(extra, parts);
    }

    public static string? Style(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? width,
        string? height,
        string? fill = null)
    {
        var widthStyle = SizeStyle("width", Resolve(horizontal, width));
        var heightStyle = SizeStyle("height", Resolve(vertical, height));
        var paint = Paint(fill);
        var fillStyle = paint is null ? null : $"background: {paint};";
        string?[] parts = [widthStyle, heightStyle, fillStyle];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
    }

    private static string? Resolve(LayoutOptions options, string? size) =>
        string.IsNullOrWhiteSpace(size) ? options.Alignment == LayoutAlignment.Fill ? null : DefaultSize : size.Trim();

    private static string? SizeStyle(string property, string? size) => size is null ? null : $"{property}: {size};";

    private static string Place(string kind, LayoutOptions options, string? size)
    {
        return options.Alignment == LayoutAlignment.Fill && !string.IsNullOrWhiteSpace(size)
            ? $"{kind}-center"
            : ClassList.Align(kind, options);
    }

    private static string Color(BoxColor color) => color switch
    {
        BoxColor.Primary => "bg-[hsl(var(--primary))] text-[hsl(var(--primary-foreground))]",
        BoxColor.Muted => "bg-[hsl(var(--muted))] text-[hsl(var(--foreground))]",
        BoxColor.Foreground => "bg-[hsl(var(--foreground))] text-[hsl(var(--background))]",
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Color is not a box color."),
    };

    private static string? Radius(RadiusScale radius) => radius switch
    {
        RadiusScale.None => null,
        RadiusScale.Sm => "rounded-[var(--radius-sm)]",
        RadiusScale.Md => "rounded-[var(--radius)]",
        RadiusScale.Lg => "rounded-[var(--radius-lg)]",
        RadiusScale.Full => "rounded-[var(--radius-full)]",
        _ => throw new ArgumentOutOfRangeException(nameof(radius), radius, "Radius is not a box radius."),
    };

    private static string? Corner(RadiusScale radius, string? lengths) =>
        string.IsNullOrWhiteSpace(lengths) ? Radius(radius) : Lengths(lengths);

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
                throw new ArgumentOutOfRangeException(nameof(lengths), lengths, "Radius needs one length or four lengths.");
            }
        }

        return trimmed.Length switch
        {
            1 => $"rounded-[{Length(trimmed[0])}]",
            4 => $"rounded-tl-[{Length(trimmed[0])}] rounded-tr-[{Length(trimmed[1])}] rounded-bl-[{Length(trimmed[2])}] rounded-br-[{Length(trimmed[3])}]",
            _ => throw new ArgumentOutOfRangeException(nameof(lengths), lengths, "Radius needs one length or four lengths."),
        };
    }

    private static string Length(string token) =>
        double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var pixels)
            ? pixels >= 0 && double.IsFinite(pixels)
                ? $"{Number(pixels)}px"
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Radius is not a CSS length.")
            : CssValue.IsLength(token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Radius is not a CSS length.");

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }

    private static string? Paint(string? fill) =>
        CssValue.Color(fill, nameof(fill), "Fill is not a CSS color or gradient.");
}
