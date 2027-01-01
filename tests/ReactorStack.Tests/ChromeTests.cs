using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class ChromeTests
{
    [Fact]
    public void Unset_writes_nothing()
    {
        Assert.Null(Chrome.Style(null, null, null));
        Assert.Null(Chrome.Style(null, null, "  "));
        Assert.Null(Chrome.Inset(null));
    }

    [Theory]
    [InlineData(0, "border-radius: 0px;")]
    [InlineData(16, "border-radius: 16px;")]
    [InlineData(12.5, "border-radius: 12.5px;")]
    public void Corner_radius_is_pixels(double radius, string expected) =>
        Assert.Equal(expected, Chrome.Style(radius, null, null));

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Corner_radius_rejects_a_value_that_is_not_a_length(double radius)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Chrome.Style(radius, null, null));

        Assert.Equal("radius", error.ParamName);
    }

    [Fact]
    public void Border_width_uses_the_theme_border_when_the_color_is_unset() =>
        Assert.Equal(
            "border-width: 2px; border-style: solid; border-color: hsl(var(--border));",
            Chrome.Style(null, 2, "  "));

    [Fact]
    public void Border_width_uses_the_given_color() =>
        Assert.Equal(
            "border-radius: 8px; border-width: 2px; border-style: solid; border-color: #b45309;",
            Chrome.Style(8, 2, " #b45309 "));

    [Fact]
    public void Border_color_without_a_width_is_still_written() =>
        Assert.Equal("border-color: rgb(180, 83, 9);", Chrome.Style(null, null, " rgb(180, 83, 9) "));

    [Theory]
    [InlineData(0, "border-width: 0px; border-style: solid; border-color: hsl(var(--border));")]
    public void Border_width_allows_zero(double width, string expected) =>
        Assert.Equal(expected, Chrome.Style(null, width, null));

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Border_width_rejects_a_value_that_is_not_a_length(double width)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Chrome.Style(null, width, null));

        Assert.Equal("width", error.ParamName);
    }

    [Theory]
    [InlineData("red!important")]
    [InlineData("red;")]
    [InlineData("red {")]
    [InlineData("red}")]
    public void Border_color_rejects_a_value_that_is_not_a_css_color(string color)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Chrome.Style(null, 2, color));

        Assert.Equal("color", error.ParamName);
    }

    [Theory]
    [InlineData(SpacingScale.None, "p-0")]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Md, "p-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_is_one_inset_on_every_side(SpacingScale padding, string expected) =>
        Assert.Equal(expected, Chrome.Inset(padding));

    [Fact]
    public void Padding_rejects_a_step_outside_the_scale()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Chrome.Inset((SpacingScale)99));

        Assert.Equal("padding", error.ParamName);
    }

    [Fact]
    public void Chrome_follows_the_type()
    {
        var type = TextStyle.Paint(null, "#b45309", null, null, null, null, null, null);
        var style = Frame.Join(type, Chrome.Style(8, 2, "#0f766e"));

        Assert.Equal(
            "color: #b45309; border-radius: 8px; border-width: 2px; border-style: solid; border-color: #0f766e;",
            style);
    }
}
