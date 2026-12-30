using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.Slider;

/// <summary>
/// Tailwind class strings and range values for <see cref="Slider"/>. The track reads the theme. The knob is a circle.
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
            "h-5",
            "appearance-none",
            "bg-transparent",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "[&::-webkit-slider-runnable-track]:h-2",
            "[&::-webkit-slider-runnable-track]:rounded-full",
            "[&::-webkit-slider-runnable-track]:bg-[linear-gradient(to_right,hsl(var(--primary))_var(--fill),hsl(var(--muted))_var(--fill))]",
            "[&::-webkit-slider-thumb]:-mt-1.5",
            "[&::-webkit-slider-thumb]:h-5",
            "[&::-webkit-slider-thumb]:w-5",
            "[&::-webkit-slider-thumb]:appearance-none",
            "[&::-webkit-slider-thumb]:rounded-full",
            "[&::-webkit-slider-thumb]:border-0",
            "[&::-webkit-slider-thumb]:bg-[hsl(var(--background))]",
            "[&::-webkit-slider-thumb]:shadow",
            "[&::-moz-range-track]:h-2",
            "[&::-moz-range-track]:rounded-full",
            "[&::-moz-range-track]:bg-[hsl(var(--muted))]",
            "[&::-moz-range-progress]:h-2",
            "[&::-moz-range-progress]:rounded-full",
            "[&::-moz-range-progress]:bg-[hsl(var(--primary))]",
            "[&::-moz-range-thumb]:h-5",
            "[&::-moz-range-thumb]:w-5",
            "[&::-moz-range-thumb]:appearance-none",
            "[&::-moz-range-thumb]:rounded-full",
            "[&::-moz-range-thumb]:border-0",
            "[&::-moz-range-thumb]:bg-[hsl(var(--background))]",
            "[&::-moz-range-thumb]:shadow",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string? Paint(string? frame, double value, double minimum, double maximum) =>
        Frame.Join(frame, $"--fill: {Fill(value, minimum, maximum)}%;");

    public static string Fill(double value, double minimum, double maximum)
    {
        Check(minimum, maximum);
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value is a finite number.");
        }

        var span = maximum - minimum;
        var fraction = span == 0 ? 0d : (Math.Clamp(value, minimum, maximum) - minimum) / span;
        return (fraction * 100).ToString("0.####", CultureInfo.InvariantCulture);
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
