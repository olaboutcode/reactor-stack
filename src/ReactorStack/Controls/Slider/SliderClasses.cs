using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.Slider;

/// <summary>
/// Tailwind class strings and range values for <see cref="Slider"/>. The track reads the theme primary color.
/// </summary>
internal static class SliderClasses
{
    /// <summary>
    /// Native range step. Any keeps the slider continuous. The HTML default step is 1.
    /// </summary>
    public const string Step = "any";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "block",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            "accent-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string MinimumText(double minimum, double maximum)
    {
        Check(minimum, maximum);
        return Format(minimum);
    }

    public static string MaximumText(double minimum, double maximum)
    {
        Check(minimum, maximum);
        return Format(maximum);
    }

    public static string ValueText(double value, double minimum, double maximum)
    {
        Check(minimum, maximum);
        return double.IsFinite(value)
            ? Format(Math.Clamp(value, minimum, maximum))
            : throw new ArgumentOutOfRangeException(nameof(value), value, "Value is a finite number.");
    }

    public static double? Next(object? value, double current, double minimum, double maximum)
    {
        Check(minimum, maximum);
        return double.IsFinite(current)
            ? Move(value, current, minimum, maximum)
            : throw new ArgumentOutOfRangeException(nameof(current), current, "Value is a finite number.");
    }

    private static double? Move(object? value, double current, double minimum, double maximum)
    {
        if (!TryRead(value, out var parsed))
        {
            return null;
        }

        var next = Math.Clamp(parsed, minimum, maximum);
        return next == current ? null : next;
    }

    private static void Check(double minimum, double maximum)
    {
        if (!double.IsFinite(minimum))
        {
            throw new ArgumentOutOfRangeException(nameof(minimum), minimum, "Minimum is a finite number.");
        }

        if (!double.IsFinite(maximum))
        {
            throw new ArgumentOutOfRangeException(nameof(maximum), maximum, "Maximum is a finite number.");
        }

        if (minimum > maximum)
        {
            throw new ArgumentOutOfRangeException(nameof(maximum), maximum, "Maximum is at least Minimum.");
        }
    }

    private static bool TryRead(object? value, out double parsed)
    {
        switch (value)
        {
            case double number when double.IsFinite(number):
                parsed = number;
                return true;
            case string text when double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number):
                parsed = number;
                return true;
            default:
                parsed = 0;
                return false;
        }
    }

    private static string Format(double value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
