using ReactorStack.Primitives;
using ReactorStack.Controls.Stepper;

namespace ReactorStack.Tests;

public sealed class StepperTests
{
    [Fact]
    public void Default_is_two_primary_buttons_around_zero()
    {
        var classes = StepperClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex min-w-0 w-full max-w-full items-center justify-between gap-[var(--spacing-sm)]",
            classes);
        Assert.Contains("bg-[hsl(var(--primary))]", StepperClasses.Button);
        Assert.Contains("text-[hsl(var(--foreground))]", StepperClasses.Value);
        Assert.Equal("0", StepperClasses.Shown(0, 0, 100, 1));
        Assert.False(StepperClasses.CanDecrease(0, 0, 100, 1));
        Assert.True(StepperClasses.CanIncrease(0, 0, 100, 1));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = StepperClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.DoesNotContain("justify-between", classes);
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Value_is_clamped_and_written_invariantly()
    {
        Assert.Equal("100", StepperClasses.Shown(140, 0, 100, 1));
        Assert.Equal("0", StepperClasses.Shown(-4, 0, 100, 1));
        Assert.Equal("2.5", StepperClasses.Shown(2.5, 0, 10, 0.5));
        Assert.False(StepperClasses.CanIncrease(100, 0, 100, 1));
        Assert.True(StepperClasses.CanDecrease(100, 0, 100, 1));
    }

    [Fact]
    public void Range_rejects_a_bad_bound_or_increment()
    {
        var minimum = Assert.Throws<ArgumentOutOfRangeException>(() => StepperClasses.Shown(0, double.NaN, 100, 1));
        Assert.Equal("minimum", minimum.ParamName);

        var maximum = Assert.Throws<ArgumentOutOfRangeException>(() => StepperClasses.Shown(0, 0, double.PositiveInfinity, 1));
        Assert.Equal("maximum", maximum.ParamName);

        var inverted = Assert.Throws<ArgumentOutOfRangeException>(() => StepperClasses.Shown(0, 2, 1, 1));
        Assert.Equal("maximum", inverted.ParamName);

        var increment = Assert.Throws<ArgumentOutOfRangeException>(() => StepperClasses.Shown(0, 0, 100, 0));
        Assert.Equal("increment", increment.ParamName);
        Assert.Contains("Increment is greater than 0.", increment.Message);

        var value = Assert.Throws<ArgumentOutOfRangeException>(() => StepperClasses.Shown(double.NaN, 0, 100, 1));
        Assert.Equal("value", value.ParamName);
    }

    [Fact]
    public void Next_value_steps_by_the_increment()
    {
        Assert.Equal(1, StepperClasses.Next(1, 0, 0, 100, 1));
        Assert.Equal(15, StepperClasses.Next(1, 10, 0, 100, 5));
        Assert.Equal(5, StepperClasses.Next(-1, 10, 0, 100, 5));
        Assert.Equal(100, StepperClasses.Next(1, 99, 0, 100, 5));
        Assert.Equal(0, StepperClasses.Next(-1, 2, 0, 100, 5));
        Assert.Null(StepperClasses.Next(1, 100, 0, 100, 1));
        Assert.Null(StepperClasses.Next(-1, 0, 0, 100, 1));
        Assert.Null(StepperClasses.Next(0, 4, 0, 100, 1));
        Assert.Equal(99, StepperClasses.Next(-1, 140, 0, 100, 1));
    }
}
