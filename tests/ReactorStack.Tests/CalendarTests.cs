using ReactorStack.Controls.Calendar;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class CalendarTests
{
    private static readonly DateTime June = new(2026, 6, 15);
    private static readonly DateTime First = new(2026, 6, 1);
    private static readonly DateTime Last = new(2026, 6, 30);

    [Fact]
    public void Card_uses_the_theme_and_the_panel_does_not()
    {
        var card = CalendarClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, true);
        var panel = CalendarClasses.Build(LayoutOptions.Start, LayoutOptions.Fill, " uppercase ", false);

        Assert.Contains(" w-full ", $" {card} ");
        Assert.Contains(" border-[hsl(var(--border))] ", $" {card} ");
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {card} ");
        Assert.Contains(" rounded-[var(--radius)] ", $" {card} ");
        Assert.Contains(" w-fit ", $" {panel} ");
        Assert.Contains(" -m-[var(--spacing-xs)] ", $" {panel} ");
        Assert.DoesNotContain(" border ", $" {panel} ");
        Assert.EndsWith("uppercase", panel);
    }

    [Fact]
    public void Selected_day_uses_primary_and_the_cursor_uses_muted()
    {
        var selected = CalendarClasses.Cell(true, true, true, true, false);
        var cursor = CalendarClasses.Cell(true, false, true, true, false);
        var outside = CalendarClasses.Cell(false, false, false, false, false);

        Assert.Contains(" bg-[hsl(var(--primary))] ", $" {selected} ");
        Assert.Contains(" text-[hsl(var(--primary-foreground))] ", $" {selected} ");
        Assert.DoesNotContain(" bg-[hsl(var(--muted))] ", $" {selected} ");
        Assert.Contains(" bg-[hsl(var(--muted))] ", $" {cursor} ");
        Assert.Contains(" text-[hsl(var(--muted-foreground))] ", $" {outside} ");
        Assert.Contains(" disabled:opacity-50 ", $" {outside} ");
    }

    [Fact]
    public void June_2026_starts_on_Sunday_and_spans_six_weeks()
    {
        var cells = CalendarClasses.Cells(June);

        Assert.Equal(42, cells.Length);
        Assert.Equal(new DateTime(2026, 5, 31), cells[0]);
        Assert.Equal(new DateTime(2026, 6, 1), cells[1]);
        Assert.Equal(new DateTime(2026, 6, 15), cells[15]);
        Assert.Equal(new DateTime(2026, 7, 11), cells[41]);
        Assert.False(CalendarClasses.InMonth(cells[0], June));
        Assert.True(CalendarClasses.InMonth(cells[1], June));
        Assert.Equal("June 2026", CalendarClasses.MonthLabel(June));
        Assert.Equal("June 15, 2026", CalendarClasses.Written(June));
        Assert.Equal("15", CalendarClasses.Number(June));
        Assert.Equal("2026-06-15", CalendarClasses.Day(June));
    }

    [Fact]
    public void Days_outside_the_bounds_cannot_be_chosen()
    {
        Assert.False(CalendarClasses.Allows(new DateTime(2026, 5, 31), First, Last));
        Assert.True(CalendarClasses.Allows(First, First, Last));
        Assert.True(CalendarClasses.Allows(Last, First, Last));
        Assert.False(CalendarClasses.Allows(new DateTime(2026, 7, 1), First, Last));
        Assert.False(CalendarClasses.CanShift(First, -1, First, Last));
        Assert.False(CalendarClasses.CanShift(First, 1, First, Last));
        Assert.True(CalendarClasses.CanShift(new DateTime(2026, 5, 1), 1, First, Last));
        Assert.Null(CalendarClasses.Step(First, -1, First, Last));
        Assert.Equal(new DateTime(2026, 6, 2), CalendarClasses.Step(First, 1, First, Last));
        Assert.Equal(Last, CalendarClasses.Anchor(First, 31, First, Last));
        Assert.Equal(June, CalendarClasses.Anchor(First, 1, June, Last));
    }

    [Fact]
    public void Empty_selection_opens_on_a_month_inside_the_bounds()
    {
        Assert.Equal(First, CalendarClasses.Visible(null, new DateTime(2026, 12, 29), First, Last));
        Assert.Equal(First, CalendarClasses.Visible(null, new DateTime(2026, 5, 2), First, Last));
        Assert.Equal(First, CalendarClasses.Visible(null, June, First, Last));
        Assert.Equal(new DateTime(2026, 12, 1), CalendarClasses.Visible(new DateTime(2026, 12, 29), First, null, null));
    }

    [Fact]
    public void Range_rejects_an_inverted_bound()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => CalendarClasses.Check(Last, First));

        Assert.Equal("maximum", error.ParamName);
    }

    [Fact]
    public void Home_lands_on_the_first_allowed_day_of_the_week()
    {
        var monday = new DateTime(2026, 6, 1);
        var next = CalendarClasses.Toward(monday, CalendarClasses.WeekStart(monday), First, Last);

        Assert.Equal(monday, next);
        Assert.Equal(new DateTime(2026, 6, 6), CalendarClasses.Toward(monday, CalendarClasses.WeekEnd(monday), First, Last));
    }
}
