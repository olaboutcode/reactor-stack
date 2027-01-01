using ReactorStack.Primitives;
using ReactorStack.Layout.Border;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class BorderTests
{
    [Fact]
    public void Default_uses_the_theme_border_and_radius()
    {
        var classes = BorderClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null,
            1,
            null,
            null);

        Assert.Equal(
            "justify-self-stretch self-stretch box-border overflow-hidden border border-[hsl(var(--border))] rounded-[var(--radius)]",
            classes);
        Assert.Null(BorderClasses.Style(null, 1));
    }

    [Fact]
    public void Padding_stroke_and_class_map_to_theme_variables()
    {
        var classes = BorderClasses.Build(
            LayoutOptions.Center,
            LayoutOptions.End,
            SpacingScale.Md,
            null,
            1,
            null,
            " w-full ");

        Assert.Equal(
            "justify-self-center self-end box-border overflow-hidden border border-[hsl(var(--border))] rounded-[var(--radius)] p-[var(--spacing-md)] w-full",
            classes);
    }

    [Theory]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_reads_the_matching_theme_step(SpacingScale padding, string expected)
    {
        var classes = BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, padding, null, 1, null, null);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Stroke_replaces_the_theme_border()
    {
        var classes = BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, " #0f172a ", 1, null, null);

        Assert.DoesNotContain("border-[hsl(var(--border))]", classes);
        Assert.Equal("border-color: #0f172a;", BorderClasses.Style(" #0f172a ", 1));
    }

    [Theory]
    [InlineData(0, "border-width: 0px;")]
    [InlineData(2, "border-width: 2px;")]
    [InlineData(1.5, "border-width: 1.5px;")]
    public void Thickness_other_than_one_is_inline(double thickness, string expected)
    {
        var classes = BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null, thickness, null, null);

        Assert.DoesNotContain(" border ", $" {classes} ");
        Assert.Equal(expected, BorderClasses.Style(null, thickness));
    }

    [Fact]
    public void Stroke_and_thickness_share_one_style() =>
        Assert.Equal("border-color: rgb(15, 23, 42); border-width: 3px;", BorderClasses.Style("rgb(15, 23, 42)", 3));

    [Theory]
    [InlineData("0", "rounded-[0px]")]
    [InlineData("1.5rem", "rounded-[1.5rem]")]
    [InlineData("24", "rounded-[24px]")]
    public void One_length_sets_every_corner(string shape, string expected)
    {
        var classes = BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null, 1, shape, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("rounded-[var(--radius)]", classes);
    }

    [Fact]
    public void Four_lengths_follow_maui_corner_order()
    {
        var commas = BorderClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null,
            1,
            "1rem, 0.25rem, 0.5rem, 0",
            null);
        var spaces = BorderClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null,
            1,
            "1rem 0.25rem 0.5rem 0",
            null);

        Assert.Equal(commas, spaces);
        Assert.Contains("rounded-tl-[1rem] rounded-tr-[0.25rem] rounded-bl-[0.5rem] rounded-br-[0px]", commas);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    public void Invalid_thickness_throws(double thickness) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null, thickness, null, null));

    [Theory]
    [InlineData("red;")]
    [InlineData("red !important")]
    public void Invalid_stroke_throws(string stroke) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BorderClasses.Style(stroke, 1));

    [Theory]
    [InlineData("1,2")]
    [InlineData("-4")]
    [InlineData("10 px")]
    public void Invalid_shape_throws(string shape) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null, 1, shape, null));

    [Fact]
    public void Unknown_padding_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BorderClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, (SpacingScale)99, null, 1, null, null));
}
