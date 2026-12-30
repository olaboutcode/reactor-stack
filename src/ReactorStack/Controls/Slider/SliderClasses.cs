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

    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        string? minimumTrack = null,
        string? maximumTrack = null,
        string? thumb = null,
        string? thumbImage = null)
    {
        var minimumColor = TextStyle.Color(minimumTrack, nameof(minimumTrack), "Minimum track color is not a CSS color.");
        var maximumColor = TextStyle.Color(maximumTrack, nameof(maximumTrack), "Maximum track color is not a CSS color.");
        var thumbColor = TextStyle.Color(thumb, nameof(thumb), "Thumb color is not a CSS color.");
        var image = ThumbImage(thumbImage);
        var customTrack = minimumColor is not null || maximumColor is not null;
        string?[] parts =
        [
            ..Face(horizontal, vertical),
            ..WebKitTrack(customTrack),
            ..Head("webkit-slider-thumb", thumbColor, image, inset: true),
            ..MozTrack(customTrack),
            ..Head("moz-range-thumb", thumbColor, image, inset: false),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    private static string[] Face(LayoutOptions horizontal, LayoutOptions vertical) =>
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
    ];

    private static string[] WebKitTrack(bool custom) =>
    [
        "[&::-webkit-slider-runnable-track]:h-2",
        "[&::-webkit-slider-runnable-track]:rounded-full",
        custom
            ? "[&::-webkit-slider-runnable-track]:bg-[linear-gradient(to_right,var(--minimum-track)_var(--fill),var(--maximum-track)_var(--fill))]"
            : "[&::-webkit-slider-runnable-track]:bg-[linear-gradient(to_right,hsl(var(--primary))_var(--fill),hsl(var(--muted))_var(--fill))]",
    ];

    private static string[] MozTrack(bool custom) =>
    [
        "[&::-moz-range-track]:h-2",
        "[&::-moz-range-track]:rounded-full",
        custom ? "[&::-moz-range-track]:bg-[var(--maximum-track)]" : "[&::-moz-range-track]:bg-[hsl(var(--muted))]",
        "[&::-moz-range-progress]:h-2",
        "[&::-moz-range-progress]:rounded-full",
        custom ? "[&::-moz-range-progress]:bg-[var(--minimum-track)]" : "[&::-moz-range-progress]:bg-[hsl(var(--primary))]",
    ];

    private static string?[] Head(string pseudo, string? thumbColor, string? image, bool inset) =>
    [
        inset ? $"[&::-{pseudo}]:-mt-1.5" : null,
        $"[&::-{pseudo}]:h-5",
        $"[&::-{pseudo}]:w-5",
        $"[&::-{pseudo}]:appearance-none",
        $"[&::-{pseudo}]:rounded-full",
        $"[&::-{pseudo}]:border-0",
        thumbColor is null ? $"[&::-{pseudo}]:bg-[hsl(var(--background))]" : $"[&::-{pseudo}]:bg-[var(--thumb)]",
        image is null ? null : $"[&::-{pseudo}]:bg-contain",
        image is null ? null : $"[&::-{pseudo}]:bg-center",
        image is null ? null : $"[&::-{pseudo}]:bg-no-repeat",
        image is null ? null : $"[&::-{pseudo}]:[background-image:var(--thumb-image)]",
        $"[&::-{pseudo}]:shadow",
    ];

    public static string? Paint(
        string? frame,
        double value,
        double minimum,
        double maximum,
        string? minimumTrack = null,
        string? maximumTrack = null,
        string? thumb = null,
        string? thumbImage = null)
    {
        var minimumColor = TextStyle.Color(minimumTrack, nameof(minimumTrack), "Minimum track color is not a CSS color.");
        var maximumColor = TextStyle.Color(maximumTrack, nameof(maximumTrack), "Maximum track color is not a CSS color.");
        var thumbColor = TextStyle.Color(thumb, nameof(thumb), "Thumb color is not a CSS color.");
        var image = ThumbImage(thumbImage);
        string?[] parts =
        [
            $"--fill: {Fill(value, minimum, maximum)}%;",
            minimumColor is null && maximumColor is null ? null : $"--minimum-track: {minimumColor ?? "hsl(var(--primary))"};",
            minimumColor is null && maximumColor is null ? null : $"--maximum-track: {maximumColor ?? "hsl(var(--muted))"};",
            thumbColor is null ? null : $"--thumb: {thumbColor};",
            image is null ? null : $"--thumb-image: url(\"{image}\");",
        ];
        var style = string.Join(' ', parts.OfType<string>());
        return Frame.Join(frame, style);
    }

    private static string? ThumbImage(string? thumbImage)
    {
        if (string.IsNullOrWhiteSpace(thumbImage))
        {
            return null;
        }

        var value = thumbImage.Trim();
        foreach (var character in value)
        {
            if (character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9')
                or ':' or '/' or '?' or '#' or '[' or ']' or '@' or '!' or '$' or '&' or '\'' or '(' or ')'
                or '*' or '+' or ',' or ';' or '=' or '.' or '-' or '_' or '~' or '%')
            {
                continue;
            }

            throw new ArgumentOutOfRangeException(nameof(thumbImage), thumbImage, "Thumb image is a URL.");
        }

        return value;
    }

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
