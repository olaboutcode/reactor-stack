using System.Globalization;

namespace ReactorStack.Primitives;

/// <summary>
/// Inline style for text color, type, spacing, and the placeholder color.
/// </summary>
internal static class TextStyle
{
    public const string PlaceholderClass = "placeholder:text-[var(--placeholder)]";

    public const string MutedPlaceholderClass = "placeholder:text-[hsl(var(--muted-foreground))]";

    public static bool HasColor(string? color) => !string.IsNullOrWhiteSpace(color);

    public static string? Color(string? value, string name, string message) => Css(value, name, message);

    public static string? Paint(
        string? frame,
        string? color,
        string? family,
        double? size,
        FontAttributes? attributes,
        double? spacing,
        TextTransform? transform,
        string? placeholder)
    {
        var ink = Css(color, nameof(color), "Text color is not a CSS color.");
        var hint = Css(placeholder, nameof(placeholder), "Placeholder color is not a CSS color.");
        string?[] parts =
        [
            ink is null ? null : $"color: {ink};",
            Family(family),
            Size(size),
            Attributes(attributes),
            Spacing(spacing),
            Case(transform),
            hint is null ? null : $"--placeholder: {hint};",
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return Frame.Join(frame, style.Length == 0 ? null : style);
    }

    private static string? Family(string? family)
    {
        if (string.IsNullOrWhiteSpace(family))
        {
            return null;
        }

        var value = family.Trim();
        return value.Contains(';') || value.Contains('{') || value.Contains('}')
            ? throw new ArgumentOutOfRangeException(nameof(family), family, "Font family is not a CSS font-family list.")
            : $"font-family: {value};";
    }

    private static string? Size(double? size)
    {
        if (size is null)
        {
            return null;
        }

        var value = size.Value;
        return double.IsFinite(value) && value >= 0
            ? $"font-size: {Number(value)}px;"
            : throw new ArgumentOutOfRangeException(nameof(size), size, "Font size is a number of pixels.");
    }

    private static string? Attributes(FontAttributes? attributes)
    {
        return attributes switch
        {
            null => null,
            FontAttributes.None => "font-weight: normal; font-style: normal;",
            FontAttributes.Bold => "font-weight: 700;",
            FontAttributes.Italic => "font-style: italic;",
            FontAttributes.Bold | FontAttributes.Italic => "font-weight: 700; font-style: italic;",
            _ => throw new ArgumentOutOfRangeException(
                nameof(attributes),
                attributes,
                "Font attributes are none, bold, italic, or both."),
        };
    }

    private static string? Spacing(double? spacing)
    {
        if (spacing is null)
        {
            return null;
        }

        var value = spacing.Value;
        return double.IsFinite(value)
            ? $"letter-spacing: {Number(value)}px;"
            : throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Character spacing is a number of pixels.");
    }

    private static string? Case(TextTransform? transform)
    {
        return transform switch
        {
            null => null,
            TextTransform.None => "text-transform: none;",
            TextTransform.Lowercase => "text-transform: lowercase;",
            TextTransform.Uppercase => "text-transform: uppercase;",
            _ => throw new ArgumentOutOfRangeException(
                nameof(transform),
                transform,
                "Text transform is none, lowercase, or uppercase."),
        };
    }

    private static string? Css(string? value, string name, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var color = value.Trim();
        foreach (var character in color)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ' ' or '#' or '(' or ')' or ',' or '.' or '%' or '/' or '-' or '_')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(name, value, message);
        }

        return color;
    }

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }
}
