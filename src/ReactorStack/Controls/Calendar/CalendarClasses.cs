using System.Globalization;
using ReactorStack.Primitives;

namespace ReactorStack.Controls.Calendar;

/// <summary>
/// Tailwind class strings and month cells for <see cref="Calendar"/>. The grid reads the theme.
/// </summary>
internal static class CalendarClasses
{
    public static readonly string[] Weekdays = ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"];

    public const string Header = "relative flex h-9 w-full items-center justify-center";

    public const string Caption = "px-10 text-sm font-medium text-[hsl(var(--foreground))]";

    public const string Grid = "mt-[var(--spacing-sm)] flex w-full flex-col";

    public const string Week = "grid w-full grid-cols-7 justify-items-center";

    public const string Weekday = "inline-flex h-9 w-9 items-center justify-center text-xs font-normal text-[hsl(var(--muted-foreground))]";

    public static string Nav(bool next)
    {
        string?[] parts =
        [
            "absolute",
            next ? "right-0" : "left-0",
            "inline-flex",
            "h-9",
            "w-9",
            "items-center",
            "justify-center",
            "rounded-[var(--radius)]",
            "text-[hsl(var(--foreground))]",
            "hover:bg-[hsl(var(--muted))]",
            "focus-visible:outline-2",
            "focus-visible:outline-offset-2",
            "focus-visible:outline-[hsl(var(--primary))]",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
        ];
        return string.Join(' ', parts);
    }

    public static string Build(LayoutOptions horizontal, LayoutOptions vertical, string? extra, bool card)
    {
        string?[] parts =
        [
            Place("justify-self", horizontal),
            Place("self", vertical),
            "min-w-0",
            "shrink-0",
            card && horizontal.Alignment == LayoutAlignment.Fill ? "w-full" : "w-fit",
            "max-w-full",
            card ? "rounded-[var(--radius)]" : "-m-[var(--spacing-xs)]",
            card ? "border" : null,
            card ? "border-[hsl(var(--border))]" : null,
            card ? "bg-[hsl(var(--background))]" : null,
            "p-[var(--spacing-md)]",
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Cell(bool inMonth, bool selected, bool cursor, bool enabled, bool today)
    {
        string?[] parts =
        [
            "inline-flex",
            "h-9",
            "w-9",
            "items-center",
            "justify-center",
            "rounded-[var(--radius)]",
            "text-sm",
            "focus-visible:outline-none",
            "disabled:cursor-not-allowed",
            "disabled:opacity-50",
            selected ? "bg-[hsl(var(--primary))]" : null,
            selected ? "text-[hsl(var(--primary-foreground))]" : null,
            !selected && enabled ? "hover:bg-[hsl(var(--muted))]" : null,
            !selected && enabled ? "focus-visible:bg-[hsl(var(--muted))]" : null,
            !selected && cursor && enabled ? "bg-[hsl(var(--muted))]" : null,
            !selected && enabled && inMonth ? "text-[hsl(var(--foreground))]" : null,
            !selected && (!enabled || !inMonth) ? "text-[hsl(var(--muted-foreground))]" : null,
            today ? "font-semibold" : null,
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static void Check(DateTime? minimum, DateTime? maximum)
    {
        if (minimum is not DateTime min || maximum is not DateTime max || min.Date <= max.Date)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(maximum), maximum, "Maximum date is at least Minimum date.");
    }

    public static DateTime? Clamp(DateTime? date, DateTime? minimum, DateTime? maximum)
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

    public static bool SameDay(DateTime? left, DateTime? right) =>
        left is null ? right is null : right is DateTime other && left.Value.Date == other.Date;

    public static bool Allows(DateTime day, DateTime? minimum, DateTime? maximum)
    {
        var afterMinimum = minimum is not DateTime min || day.Date >= min.Date;
        var beforeMaximum = maximum is not DateTime max || day.Date <= max.Date;
        return afterMinimum && beforeMaximum;
    }

    public static string Day(DateTime date) => date.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static string Written(DateTime date) => date.Date.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);

    public static string Number(DateTime date) => date.Day.ToString(CultureInfo.InvariantCulture);

    public static string MonthLabel(DateTime month) => Month(month).ToString("MMMM yyyy", CultureInfo.InvariantCulture);

    public static DateTime Month(DateTime day) => new(day.Year, day.Month, 1);

    public static bool InMonth(DateTime day, DateTime month) => day.Year == month.Year && day.Month == month.Month;

    public static DateTime Visible(DateTime? shown, DateTime today, DateTime? minimum, DateTime? maximum)
    {
        var month = shown is DateTime day ? Month(day) : Month(today);
        if (shown is null && !Allows(today, minimum, maximum))
        {
            month = minimum is DateTime min && today.Date < min.Date
                ? Month(min)
                : maximum is DateTime max && today.Date > max.Date
                    ? Month(max)
                    : month;
        }

        return month;
    }

    public static DateTime[] Cells(DateTime month)
    {
        var first = Month(month);
        var start = first.AddDays(-(int)first.DayOfWeek);
        var days = new DateTime[42];
        for (var index = 0; index < days.Length; index++)
        {
            days[index] = start.AddDays(index);
        }

        return days;
    }

    public static DateTime Shift(DateTime month, int delta) => Month(month).AddMonths(delta);

    public static bool CanShift(DateTime month, int delta, DateTime? minimum, DateTime? maximum)
    {
        var next = Shift(month, delta);
        var last = next.AddMonths(1).AddDays(-1);
        var beforeMaximum = maximum is not DateTime max || next <= max.Date;
        var afterMinimum = minimum is not DateTime min || last >= min.Date;
        return beforeMaximum && afterMinimum;
    }

    public static DateTime Anchor(DateTime month, int day, DateTime? minimum, DateTime? maximum)
    {
        var first = Month(month);
        var length = DateTime.DaysInMonth(first.Year, first.Month);
        var preferred = new DateTime(first.Year, first.Month, Math.Clamp(day, 1, length));
        if (Allows(preferred, minimum, maximum))
        {
            return preferred;
        }

        DateTime? fallback = null;
        foreach (var cell in Cells(first))
        {
            if (!InMonth(cell, first) || !Allows(cell, minimum, maximum))
            {
                continue;
            }

            fallback ??= cell;
            if (cell >= preferred)
            {
                return cell;
            }
        }

        return fallback ?? preferred;
    }

    public static DateTime? Step(DateTime cursor, int delta, DateTime? minimum, DateTime? maximum)
    {
        if (delta == 0)
        {
            return Allows(cursor, minimum, maximum) ? cursor.Date : null;
        }

        var day = cursor.Date;
        for (var guard = 0; guard < 800; guard++)
        {
            try
            {
                day = day.AddDays(delta);
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }

            if (Allows(day, minimum, maximum))
            {
                return day;
            }
        }

        return null;
    }

    public static DateTime WeekStart(DateTime day) => day.Date.AddDays(-(int)day.DayOfWeek);

    public static DateTime WeekEnd(DateTime day) => WeekStart(day).AddDays(6);

    public static DateTime? Toward(DateTime cursor, DateTime target, DateTime? minimum, DateTime? maximum)
    {
        if (target.Date == cursor.Date)
        {
            return Allows(cursor, minimum, maximum) ? cursor.Date : null;
        }

        var step = target.Date < cursor.Date ? 1 : -1;
        var day = target.Date;
        while (true)
        {
            if (Allows(day, minimum, maximum))
            {
                return day;
            }

            if (day.Date == cursor.Date)
            {
                return null;
            }

            try
            {
                day = day.AddDays(step);
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
        }
    }

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
