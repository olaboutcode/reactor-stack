using System.Globalization;

namespace ReactorStack.Primitives;

/// <summary>
/// Corner radius, border, and padding for a button.
/// </summary>
internal static class Chrome
{
    /// <summary>
    /// Border radius and border. Unset writes nothing. A set width with no color uses the theme border.
    /// </summary>
    public static string? Style(double? radius, double? width, string? color)
    {
        var paint = TextStyle.Color(color, nameof(color), "Border color is not a CSS color.");
        string?[] parts =
        [
            Radius(radius),
            Border(width, paint),
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return style.Length == 0 ? null : style;
    }

    /// <summary>
    /// Uniform padding class. Unset writes nothing. None is no padding.
    /// </summary>
    public static string? Inset(LayoutSpacing? padding)
    {
        return padding switch
        {
            null => null,
            LayoutSpacing.None => "p-0",
            LayoutSpacing.Xs => "p-[var(--spacing-xs)]",
            LayoutSpacing.Sm => "p-[var(--spacing-sm)]",
            LayoutSpacing.Md => "p-[var(--spacing-md)]",
            LayoutSpacing.Lg => "p-[var(--spacing-lg)]",
            LayoutSpacing.Xl => "p-[var(--spacing-xl)]",
            _ => throw new ArgumentOutOfRangeException(nameof(padding), padding, "Padding is not a theme step."),
        };
    }

    private static string? Radius(double? radius)
    {
        if (radius is null)
        {
            return null;
        }

        var value = radius.Value;
        return double.IsFinite(value) && value >= 0
            ? $"border-radius: {Number(value)}px;"
            : throw new ArgumentOutOfRangeException(nameof(radius), radius, "Corner radius is a number of pixels.");
    }

    private static string? Border(double? width, string? color)
    {
        if (width is null)
        {
            return color is null ? null : $"border-color: {color};";
        }

        var value = width.Value;
        var paint = color ?? "hsl(var(--border))";
        return double.IsFinite(value) && value >= 0
            ? $"border-width: {Number(value)}px; border-style: solid; border-color: {paint};"
            : throw new ArgumentOutOfRangeException(nameof(width), width, "Border width is a number of pixels.");
    }

    private static string Number(double value)
    {
        var text = value.ToString("0.########", CultureInfo.InvariantCulture);
        var dot = text.IndexOf('.', StringComparison.Ordinal);
        return dot < 0 ? text : text.TrimEnd('0').TrimEnd('.');
    }
}
