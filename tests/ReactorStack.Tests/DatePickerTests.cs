using ReactorStack.Primitives;
using ReactorStack.Controls.DatePicker;

namespace ReactorStack.Tests;

public sealed class DatePickerTests
{
    private static readonly DateTime June = new(2026, 6, 15, 13, 0, 0);
    private static readonly DateTime First = new(2026, 6, 1);
    private static readonly DateTime Last = new(2026, 6, 30);

    [Fact]
    public void Default_is_a_native_date_in_the_theme_field()
    {
        var classes = DatePickerClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 w-full max-w-full rounded-[var(--radius)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] px-[var(--spacing-md)] py-[var(--spacing-sm)] text-sm text-[hsl(var(--foreground))] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))] disabled:cursor-not-allowed disabled:opacity-50",
            classes);
        Assert.Equal(string.Empty, DatePickerClasses.Shown(null, null, null));
        Assert.Null(DatePickerClasses.Bound(null, null, null));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = DatePickerClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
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
