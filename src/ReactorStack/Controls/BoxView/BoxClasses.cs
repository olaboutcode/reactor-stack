using System.Globalization;

using ReactorStack.Primitives;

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
        BoxRadius radius,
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
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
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

    private static string Place(string kind, LayoutOptions options, string? size) =>
        options.Alignment == LayoutAlignment.Fill && !string.IsNullOrWhiteSpace(size)
            ? $"{kind}-center"
            : options.Alignment switch
            {
                LayoutAlignment.Start => $"{kind}-start",
                LayoutAlignment.Center => $"{kind}-center",
                LayoutAlignment.End => $"{kind}-end",
                LayoutAlignment.Fill => $"{kind}-stretch",
                _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
            };

    private static string Color(BoxColor color) => color switch
    {
        BoxColor.Primary => "bg-[hsl(var(--primary))] text-[hsl(var(--primary-foreground))]",
        BoxColor.Muted => "bg-[hsl(var(--muted))] text-[hsl(var(--foreground))]",
        BoxColor.Foreground => "bg-[hsl(var(--foreground))] text-[hsl(var(--background))]",
        _ => throw new ArgumentOutOfRangeException(nameof(color), color, "Color is not a box color."),
    };

    private static string? Radius(BoxRadius radius) => radius switch
    {
        BoxRadius.None => null,
        BoxRadius.Sm => "rounded-[var(--radius-sm)]",
        BoxRadius.Md => "rounded-[var(--radius)]",
        BoxRadius.Lg => "rounded-[var(--radius-lg)]",
        BoxRadius.Full => "rounded-[var(--radius-full)]",
        _ => throw new ArgumentOutOfRangeException(nameof(radius), radius, "Radius is not a box radius."),
    };

    private static string? Corner(BoxRadius radius, string? lengths) =>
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
            : IsCssLength(token)
                ? token
                : throw new ArgumentOutOfRangeException(nameof(token), token, "Radius is not a CSS length.");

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

    private static string? Paint(string? fill)
    {
        if (string.IsNullOrWhiteSpace(fill))
        {
            return null;
        }

        var value = fill.Trim();
        foreach (var character in value)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ' ' or '#' or '(' or ')' or ',' or '.' or '%' or '/' or '-' or '_')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(nameof(fill), fill, "Fill is not a CSS color or gradient.");
        }

        return value;
    }
}
