using ReactorStack.Controls.DatePicker;

namespace ReactorStack.Tests;

public sealed class DatePickerTests
{
    private static readonly DateTime June = new(2026, 6, 15, 13, 0, 0);
    private static readonly DateTime First = new(2026, 6, 1);
    private static readonly DateTime Last = new(2026, 6, 30);

    [Fact]
    public void Trigger_is_a_theme_field()
    {
        var classes = DatePickerClasses.Trigger();

        Assert.Contains(" border-[hsl(var(--border))] ", $" {classes} ");
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {classes} ");
        Assert.Contains(" text-sm ", $" {classes} ");
        Assert.Contains(" focus-visible:outline-[hsl(var(--primary))] ", $" {classes} ");
        Assert.Contains(" disabled:opacity-50 ", $" {classes} ");
        Assert.DoesNotContain(" justify-self-stretch ", $" {classes} ");
        Assert.Equal(DatePickerClasses.Prompt, DatePickerClasses.Caption(null, null, null));
        Assert.True(DatePickerClasses.Prompting(null, null, null));
        Assert.Contains("text-[hsl(var(--muted-foreground))]", DatePickerClasses.Ink(true));
        Assert.Contains("text-[hsl(var(--foreground))]", DatePickerClasses.Ink(false));
        Assert.Equal(string.Empty, DatePickerClasses.Shown(null, null, null));
        Assert.Null(DatePickerClasses.Bound(null, null, null));
    }

    [Fact]
    public void Caption_is_the_written_day()
    {
        Assert.Equal("June 15, 2026", DatePickerClasses.Caption(June, null, null));
        Assert.False(DatePickerClasses.Prompting(June, null, null));
        Assert.Equal("June 1, 2026", DatePickerClasses.Caption(new DateTime(2026, 5, 1), First, Last));
    }

    [Fact]
    public void Day_is_written_invariantly_and_clamped()
    {
        Assert.Equal("2026-06-15", DatePickerClasses.Shown(June, null, null));
        Assert.Equal("2026-06-01", DatePickerClasses.Shown(new DateTime(2026, 5, 1), First, Last));
        Assert.Equal("2026-06-30", DatePickerClasses.Shown(new DateTime(2026, 7, 1, 8, 0, 0), First, Last));
        Assert.Equal("2026-06-01", DatePickerClasses.Bound(First, First, Last));
        Assert.Equal("2026-06-30", DatePickerClasses.Bound(Last, First, Last));
    }

    [Fact]
    public void Range_rejects_an_inverted_bound()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => DatePickerClasses.Shown(null, Last, First));

        Assert.Equal("maximum", error.ParamName);
    }

    [Fact]
    public void Next_day_comes_from_the_event()
    {
        Assert.True(DatePickerClasses.TryNext("2026-06-15", null, null, null, out var next));
        Assert.Equal(new DateTime(2026, 6, 15), next);

        Assert.True(DatePickerClasses.TryNext(June, null, First, Last, out next));
        Assert.Equal(new DateTime(2026, 6, 15), next);

        Assert.False(DatePickerClasses.TryNext("2026-06-15", June, null, null, out _));

        Assert.True(DatePickerClasses.TryNext("", June, null, null, out next));
        Assert.Null(next);

        Assert.False(DatePickerClasses.TryNext("", null, null, null, out _));
        Assert.False(DatePickerClasses.TryNext("nope", null, null, null, out _));
        Assert.False(DatePickerClasses.TryNext(null, June, null, null, out _));

        Assert.True(DatePickerClasses.TryNext("2026-05-01", null, First, Last, out next));
        Assert.Equal(First, next);
    }
}
