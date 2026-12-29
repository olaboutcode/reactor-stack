using ReactorStack.Primitives;
using ReactorStack.Controls.Slider;

namespace ReactorStack.Tests;

public sealed class SliderTests
{
    [Fact]
    public void Default_is_a_native_range_in_the_theme_primary()
    {
        var classes = SliderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 w-full max-w-full accent-[hsl(var(--primary))] disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))]",
            classes);
        Assert.Equal("any", SliderClasses.Step);
        Assert.Equal("0", SliderClasses.MinimumText(0, 1));
        Assert.Equal("1", SliderClasses.MaximumText(0, 1));
        Assert.Equal("0", SliderClasses.ValueText(0, 0, 1));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = SliderClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Value_is_clamped_and_written_invariantly()
    {
        Assert.Equal("1", SliderClasses.ValueText(5, 0, 1));
        Assert.Equal("0", SliderClasses.ValueText(-1, 0, 1));
        Assert.Equal("0.5", SliderClasses.ValueText(0.5, 0, 1));
        Assert.Equal("3", SliderClasses.ValueText(9, 3, 3));
        Assert.Equal("100", SliderClasses.MaximumText(0, 100));
    }

    [Fact]
    public void Range_rejects_a_non_finite_or_inverted_bound()
    {
        var minimum = Assert.Throws<ArgumentOutOfRangeException>(() => SliderClasses.MinimumText(double.NaN, 1));
        Assert.Equal("minimum", minimum.ParamName);

        var maximum = Assert.Throws<ArgumentOutOfRangeException>(() => SliderClasses.MaximumText(0, double.PositiveInfinity));
        Assert.Equal("maximum", maximum.ParamName);

        var inverted = Assert.Throws<ArgumentOutOfRangeException>(() => SliderClasses.MinimumText(2, 1));
        Assert.Equal("maximum", inverted.ParamName);

        var value = Assert.Throws<ArgumentOutOfRangeException>(() => SliderClasses.ValueText(double.NaN, 0, 1));
        Assert.Equal("value", value.ParamName);
    }

    [Fact]
    public void Next_value_comes_from_the_event()
    {
        Assert.Equal(0.25, SliderClasses.Next("0.25", 0, 0, 1));
        Assert.Equal(0.25, SliderClasses.Next(0.25, 0, 0, 1));
        Assert.Null(SliderClasses.Next("0.25", 0.25, 0, 1));
        Assert.Equal(1, SliderClasses.Next("9", 0, 0, 1));
        Assert.Equal(0, SliderClasses.Next("-1", 0.5, 0, 1));
        Assert.Null(SliderClasses.Next("-1", 0, 0, 1));
        Assert.Null(SliderClasses.Next("nope", 0, 0, 1));
        Assert.Null(SliderClasses.Next(null, 0, 0, 1));
        Assert.Null(SliderClasses.Next(double.NaN, 0, 0, 1));
    }
}
