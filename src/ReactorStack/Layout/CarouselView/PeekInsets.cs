using System.Globalization;

namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// Reads <c>PeekAreaInsets</c>. One length insets the cross axis. Four lengths are left, top, right, and bottom.
/// </summary>
internal static class PeekInsets
{
    /// <summary>
    /// Parses the inset text. Blank is flush.
    /// </summary>
    public static (double Left, double Top, double Right, double Bottom) Parse(string? text, bool horizontal)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return (0, 0, 0, 0);
        }

        var parts = text.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length switch
        {
            1 => One(parts[0], horizontal),
            4 => (Length(parts[0]), Length(parts[1]), Length(parts[2]), Length(parts[3])),
            _ => throw new ArgumentException("Peek insets are one length or four lengths.", nameof(text)),
        };
    }

    private static (double Left, double Top, double Right, double Bottom) One(string token, bool horizontal)
    {
        var length = Length(token);
        return horizontal ? (0, length, 0, length) : (length, 0, length, 0);
    }

    private static double Length(string token)
    {
        var parsed = double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value);
        return !parsed
            ? throw new ArgumentException("Peek inset is zero or more.", nameof(token))
            : !double.IsFinite(value) || value < 0
                ? throw new ArgumentOutOfRangeException(nameof(token), value, "Peek inset is zero or more.")
                : value;
    }
}
