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
            "justify-self-stretch self-stretch block min-w-0 w-full max-w-full h-5 appearance-none bg-transparent disabled:cursor-not-allowed disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))] [&::-webkit-slider-runnable-track]:h-2 [&::-webkit-slider-runnable-track]:rounded-full [&::-webkit-slider-runnable-track]:bg-[linear-gradient(to_right,hsl(var(--primary))_var(--fill),hsl(var(--muted))_var(--fill))] [&::-webkit-slider-thumb]:-mt-1.5 [&::-webkit-slider-thumb]:h-5 [&::-webkit-slider-thumb]:w-5 [&::-webkit-slider-thumb]:appearance-none [&::-webkit-slider-thumb]:rounded-full [&::-webkit-slider-thumb]:border-0 [&::-webkit-slider-thumb]:bg-[hsl(var(--background))] [&::-webkit-slider-thumb]:shadow [&::-moz-range-track]:h-2 [&::-moz-range-track]:rounded-full [&::-moz-range-track]:bg-[hsl(var(--muted))] [&::-moz-range-progress]:h-2 [&::-moz-range-progress]:rounded-full [&::-moz-range-progress]:bg-[hsl(var(--primary))] [&::-moz-range-thumb]:h-5 [&::-moz-range-thumb]:w-5 [&::-moz-range-thumb]:appearance-none [&::-moz-range-thumb]:rounded-full [&::-moz-range-thumb]:border-0 [&::-moz-range-thumb]:bg-[hsl(var(--background))] [&::-moz-range-thumb]:shadow",
            classes);
        Assert.Contains(" [&::-webkit-slider-thumb]:h-5 ", $" {classes} ");
        Assert.Contains(" [&::-webkit-slider-thumb]:w-5 ", $" {classes} ");
        Assert.Contains(" [&::-moz-range-thumb]:h-5 ", $" {classes} ");
        Assert.Contains(" [&::-moz-range-thumb]:w-5 ", $" {classes} ");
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
        Assert.Equal("0", SliderClasses.Fill(0, 0, 1));
        Assert.Equal("50", SliderClasses.Fill(0.5, 0, 1));
        Assert.Equal("100", SliderClasses.Fill(2, 0, 1));
        Assert.Equal("50", SliderClasses.Fill(15, 10, 20));
        Assert.Equal("0", SliderClasses.Fill(3, 3, 3));
        Assert.Equal("--fill: 50%;", SliderClasses.Paint(null, 0.5, 0, 1));
        Assert.Equal("width: 12rem; --fill: 0%;", SliderClasses.Paint("width: 12rem;", 0, 0, 1));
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

    [Fact]
    public void Unset_colors_keep_the_theme_track_and_the_circle()
    {
        var plain = SliderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(plain, SliderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, " ", " ", " ", " "));
        Assert.Equal("--fill: 40%;", SliderClasses.Paint(null, 0.4, 0, 1, " ", " ", " ", " "));
    }

    [Fact]
    public void Colors_and_a_thumb_image_are_variables()
    {
        var classes = SliderClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null,
            "#b45309",
            "#e2e8f0",
            "#0f766e",
            " image-mark.svg ");

        Assert.Contains("var(--minimum-track)_var(--fill),var(--maximum-track)_var(--fill)", classes);
        Assert.Contains("[&::-webkit-slider-thumb]:bg-[var(--thumb)]", classes);
        Assert.Contains("[&::-moz-range-thumb]:[background-image:var(--thumb-image)]", classes);
        Assert.DoesNotContain("hsl(var(--primary))_var(--fill)", classes);
        Assert.Equal(
            "--fill: 50%; --minimum-track: #b45309; --maximum-track: hsl(var(--muted)); --thumb: #0f766e;",
            SliderClasses.Paint(null, 0.5, 0, 1, " #b45309 ", null, " #0f766e ", null));
        Assert.Equal(
            "width: 12rem; --fill: 50%; --minimum-track: hsl(var(--primary)); --maximum-track: #e2e8f0; --thumb-image: url(\"image-mark.svg\");",
            SliderClasses.Paint("width: 12rem;", 0.5, 0, 1, null, " #e2e8f0 ", " ", " image-mark.svg "));
    }

    [Theory]
    [InlineData("red!important")]
    [InlineData("red;")]
    public void Track_color_rejects_a_value_that_is_not_a_css_color(string color)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
            SliderClasses.Paint(null, 0, 0, 1, color, null, null, null));

        Assert.Equal("minimumTrack", error.ParamName);
    }

    [Fact]
    public void Thumb_image_rejects_a_value_that_is_not_a_url()
    {
        var quote = Assert.Throws<ArgumentOutOfRangeException>(() =>
            SliderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null, null, null, "mark\".svg"));
        var space = Assert.Throws<ArgumentOutOfRangeException>(() =>
            SliderClasses.Paint(null, 0, 0, 1, null, null, null, "mark svg"));

        Assert.Equal("thumbImage", quote.ParamName);
        Assert.Equal("thumbImage", space.ParamName);
    }
}
