using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.DatePicker;

/// <summary>
/// Tailwind class strings and calendar days for <see cref="DatePicker"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class DatePickerClasses
{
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
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "px-[var(--spacing-md)]",
            "py-[var(--spacing-sm)]",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Shown(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        Check(minimum, maximum);
        var day = Clamp(date, minimum, maximum);
        return day is null ? string.Empty : Day(day.Value);
    }

    public static string? Bound(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        Check(minimum, maximum);
        return date is null ? null : Day(date.Value);
    }

    public static bool TryNext(object? value, DateTime? current, DateTime? minimum, DateTime? maximum, out DateTime? next)
    {
        Check(minimum, maximum);
        if (!TryRead(value, out var parsed))
        {
            next = null;
            return false;
        }

        next = Clamp(parsed, minimum, maximum);
        return !SameDay(next, current);
    }

    private static void Check(DateTime? minimum, DateTime? maximum)
    {
        if (minimum is not DateTime min || maximum is not DateTime max || min.Date <= max.Date)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(maximum), maximum, "Maximum date is at least Minimum date.");
    }

    private static DateTime? Clamp(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        if (date is not DateTime day)
        {
            return null;
        }

        day = day.Date;
        if (minimum is DateTime min && day < min.Date)
        {
            day = min.Date;
        }

        if (maximum is DateTime max && day > max.Date)
        {
            day = max.Date;
        }

        return day;
    }

    private static bool TryRead(object? value, out DateTime? parsed)
    {
        switch (value)
        {
            case DateTime date:
                parsed = date.Date;
                return true;
            case string text when string.IsNullOrWhiteSpace(text):
                parsed = null;
                return true;
            case string text when DateTime.TryParseExact(
                text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var day):
                parsed = day;
                return true;
            default:
                parsed = null;
                return false;
        }
    }

    private static bool SameDay(DateTime? left, DateTime? right) =>
        left is null ? right is null : right is DateTime other && left.Value.Date == other.Date;

    private static string Day(DateTime date) => date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
