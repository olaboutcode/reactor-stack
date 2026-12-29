using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.Stepper;

/// <summary>
/// Tailwind class strings and step values for <see cref="Stepper"/>. The buttons read the theme primary color.
/// </summary>
internal static class StepperClasses
{
    /// <summary>
    /// Classes for one step button.
    /// </summary>
    public const string Button =
        "inline-flex h-9 w-9 items-center justify-center rounded-[var(--radius)] bg-[hsl(var(--primary))] text-sm font-medium text-[hsl(var(--primary-foreground))] hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]";

    /// <summary>
    /// Classes for the current value.
    /// </summary>
    public const string Value =
        "min-w-12 text-center text-sm text-[hsl(var(--foreground))] tabular-nums";

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "inline-flex",
            "min-w-0",
            horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            "items-center",
            horizontal.Alignment == LayoutAlignment.Fill ? "justify-between" : null,
            "gap-[var(--spacing-sm)]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Shown(double value, double minimum, double maximum, double increment)
    {
        Check(minimum, maximum, increment, value);
        return Format(Clamp(value, minimum, maximum));
    }

    public static bool CanDecrease(double value, double minimum, double maximum, double increment)
    {
        Check(minimum, maximum, increment, value);
        return Clamp(value, minimum, maximum) > minimum;
    }

    public static bool CanIncrease(double value, double minimum, double maximum, double increment)
    {
        Check(minimum, maximum, increment, value);
        return Clamp(value, minimum, maximum) < maximum;
    }

    public static double? Next(int direction, double value, double minimum, double maximum, double increment)
    {
        Check(minimum, maximum, increment, value);
        var current = Clamp(value, minimum, maximum);
        var next = Clamp(current + (direction * increment), minimum, maximum);
        return next == current ? null : next;
    }

    private static void Check(double minimum, double maximum, double increment, double value)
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

        if (!double.IsFinite(increment) || increment <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(increment), increment, "Increment is greater than 0.");
        }

        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value is a finite number.");
        }
    }

    private static double Clamp(double value, double minimum, double maximum) =>
        Math.Clamp(value, minimum, maximum);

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
