using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.TimePicker;

/// <summary>
/// Tailwind class strings and clock values for <see cref="TimePicker"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class TimePickerClasses
{
    private static readonly string[] Formats =
    [
        "hh\\:mm",
        "hh\\:mm\\:ss",
        "hh\\:mm\\:ss\\.f",
        "hh\\:mm\\:ss\\.ff",
        "hh\\:mm\\:ss\\.fff",
    ];

    public static string Build(
        LayoutOptions horizontal,
        LayoutOptions vertical,
        string? extra,
        bool sized = false,
        bool colored = false)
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
            sized ? null : "text-sm",
            colored ? null : "text-[hsl(var(--foreground))]",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Shown(TimeSpan? time)
    {
        Check(time);
        return time is null ? string.Empty : Text(Clock(time.Value));
    }

    public static string Step(TimeSpan? time)
    {
        Check(time);
        if (time is not TimeSpan clock)
        {
            return "60";
        }

        clock = Clock(clock);
        return clock.Milliseconds != 0 ? "0.001" : clock.Seconds != 0 ? "1" : "60";
    }

    public static bool TryNext(object? value, TimeSpan? current, out TimeSpan? next)
    {
        Check(current);
        if (!TryRead(value, out var parsed))
        {
            next = null;
            return false;
        }

        next = parsed;
        return !Same(next, current);
    }

    private static void Check(TimeSpan? time)
    {
        if (time is not TimeSpan clock || (clock >= TimeSpan.Zero && clock < TimeSpan.FromHours(24)))
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(time), time, "Time is a time of day.");
    }

    private static TimeSpan Clock(TimeSpan time)
    {
        var ticks = time.Ticks - (time.Ticks % TimeSpan.TicksPerMillisecond);
        return TimeSpan.FromTicks(ticks);
    }

    private static bool TryRead(object? value, out TimeSpan? parsed)
    {
        switch (value)
        {
            case TimeSpan time when time >= TimeSpan.Zero && time < TimeSpan.FromHours(24):
                parsed = Clock(time);
                return true;
            case string text when string.IsNullOrWhiteSpace(text):
                parsed = null;
                return true;
            case string text when TimeSpan.TryParseExact(
                text,
                Formats,
                CultureInfo.InvariantCulture,
                out var clock) && clock >= TimeSpan.Zero && clock < TimeSpan.FromHours(24):
                parsed = Clock(clock);
                return true;
            default:
                parsed = null;
                return false;
        }
    }

    private static bool Same(TimeSpan? left, TimeSpan? right) =>
        left is null ? right is null : right is TimeSpan other && left.Value == Clock(other);

    private static string Text(TimeSpan time) => time.Milliseconds != 0
        ? time.ToString("hh\\:mm\\:ss\\.fff", CultureInfo.InvariantCulture)
        : time.ToString(time.Seconds != 0 ? "hh\\:mm\\:ss" : "hh\\:mm", CultureInfo.InvariantCulture);

    private static string Place(string kind, LayoutOptions options)
    {
        return options.Alignment switch
        {
            LayoutAlignment.Start => $"{kind}-start",
            LayoutAlignment.Center => $"{kind}-center",
            LayoutAlignment.End => $"{kind}-end",
            LayoutAlignment.Fill => $"{kind}-stretch",
            _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
        };
    }
}
