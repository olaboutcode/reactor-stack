using System.Globalization;
using ReactorStack.Controls.Calendar;

namespace ReactorStack.Controls.DatePicker;

/// <summary>
/// Tailwind class strings and selected days for <see cref="DatePicker"/>. The field reads the theme border, background, and foreground.
/// </summary>
internal static class DatePickerClasses
{
    public const string Prompt = "Pick a date";

    public const string Icon = "h-4 w-4 shrink-0 text-[hsl(var(--muted-foreground))]";

    public static string Trigger(bool sized = false)
    {
        string?[] parts =
        [
            "inline-flex",
            "h-full",
            "w-full",
            "items-center",
            "justify-start",
            "gap-[var(--spacing-sm)]",
            "rounded-[var(--radius)]",
            "border",
            "border-[hsl(var(--border))]",
            "bg-[hsl(var(--background))]",
            "px-[var(--spacing-md)]",
            "py-[var(--spacing-sm)]",
            "text-left",
            sized ? null : "text-sm",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Ink(bool prompt, bool colored = false)
    {
        return prompt
            ? "min-w-0 truncate text-[hsl(var(--muted-foreground))]"
            : colored
                ? "min-w-0 truncate"
                : "min-w-0 truncate text-[hsl(var(--foreground))]";
    }

    public static string Caption(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        CalendarClasses.Check(minimum, maximum);
        var day = CalendarClasses.Clamp(date, minimum, maximum);
        return day is null ? Prompt : CalendarClasses.Written(day.Value);
    }

    public static bool Prompting(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        CalendarClasses.Check(minimum, maximum);
        return CalendarClasses.Clamp(date, minimum, maximum) is null;
    }

    public static string Shown(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        CalendarClasses.Check(minimum, maximum);
        var day = CalendarClasses.Clamp(date, minimum, maximum);
        return day is null ? string.Empty : CalendarClasses.Day(day.Value);
    }

    public static string? Bound(DateTime? date, DateTime? minimum, DateTime? maximum)
    {
        CalendarClasses.Check(minimum, maximum);
        return date is null ? null : CalendarClasses.Day(date.Value);
    }

    public static bool TryNext(object? value, DateTime? current, DateTime? minimum, DateTime? maximum, out DateTime? next)
    {
        CalendarClasses.Check(minimum, maximum);
        if (!TryRead(value, out var parsed))
        {
            next = null;
            return false;
        }

        next = CalendarClasses.Clamp(parsed, minimum, maximum);
        return !CalendarClasses.SameDay(next, current);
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
}
