using ReactorStack.Primitives;
using ReactorStack.Controls.TimePicker;

namespace ReactorStack.Tests;

public sealed class TimePickerTests
{
    private static readonly TimeSpan Afternoon = new(14, 30, 0);
    private static readonly TimeSpan WithSeconds = new(9, 15, 30);
    private static readonly TimeSpan WithFraction = new(0, 1, 2, 3, 4);

    [Fact]
    public void Default_is_a_native_time_in_the_theme_field()
    {
        var classes = TimePickerClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 w-full max-w-full rounded-[var(--radius)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] px-[var(--spacing-md)] py-[var(--spacing-sm)] text-sm text-[hsl(var(--foreground))] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))] disabled:cursor-not-allowed disabled:opacity-50",
            classes);
        Assert.Equal(string.Empty, TimePickerClasses.Shown(null));
        Assert.Equal("60", TimePickerClasses.Step(null));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = TimePickerClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Time_is_written_invariantly()
    {
        Assert.Equal("00:00", TimePickerClasses.Shown(TimeSpan.Zero));
        Assert.Equal("60", TimePickerClasses.Step(TimeSpan.Zero));
        Assert.Equal("14:30", TimePickerClasses.Shown(Afternoon));
        Assert.Equal("60", TimePickerClasses.Step(Afternoon));
        Assert.Equal("09:15:30", TimePickerClasses.Shown(WithSeconds));
        Assert.Equal("1", TimePickerClasses.Step(WithSeconds));
        Assert.Equal("01:02:03.004", TimePickerClasses.Shown(WithFraction));
        Assert.Equal("0.001", TimePickerClasses.Step(WithFraction));
    }

    [Fact]
    public void Time_rejects_a_value_outside_the_day()
    {
        var negative = Assert.Throws<ArgumentOutOfRangeException>(() => TimePickerClasses.Shown(TimeSpan.FromMinutes(-1)));
        var day = Assert.Throws<ArgumentOutOfRangeException>(() => TimePickerClasses.Shown(TimeSpan.FromHours(24)));

        Assert.Equal("time", negative.ParamName);
        Assert.Equal("time", day.ParamName);
        Assert.Contains("Time is a time of day.", negative.Message);
    }

    [Fact]
    public void Next_time_comes_from_the_event()
    {
        Assert.True(TimePickerClasses.TryNext("14:30", null, out var next));
        Assert.Equal(Afternoon, next);

        Assert.True(TimePickerClasses.TryNext("09:15:30", null, out next));
        Assert.Equal(WithSeconds, next);

        Assert.True(TimePickerClasses.TryNext("01:02:03.004", null, out next));
        Assert.Equal(new TimeSpan(0, 1, 2, 3, 4), next);

        Assert.False(TimePickerClasses.TryNext("14:30", Afternoon, out _));
        Assert.False(TimePickerClasses.TryNext("14:30:00", Afternoon, out _));

        Assert.True(TimePickerClasses.TryNext("", Afternoon, out next));
        Assert.Null(next);

        Assert.False(TimePickerClasses.TryNext("", null, out _));
        Assert.False(TimePickerClasses.TryNext("nope", null, out _));
        Assert.False(TimePickerClasses.TryNext(null, Afternoon, out _));
        Assert.False(TimePickerClasses.TryNext(TimeSpan.FromHours(25), null, out _));
        Assert.False(TimePickerClasses.TryNext("24:00", null, out _));

        Assert.True(TimePickerClasses.TryNext("00:00", null, out next));
        Assert.Equal(TimeSpan.Zero, next);
    }
}
