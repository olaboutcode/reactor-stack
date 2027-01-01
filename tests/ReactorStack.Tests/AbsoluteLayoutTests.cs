using ReactorStack.Layout.AbsoluteLayout;
using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class AbsoluteLayoutTests
{
    [Fact]
    public void Default_fills_its_parent()
    {
        var classes = AbsoluteLayoutClasses.Build(
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null);

        Assert.Equal("flex flex-col justify-self-stretch self-stretch", classes);
    }

    [Fact]
    public void Alignment_padding_and_class_are_appended()
    {
        var classes = AbsoluteLayoutClasses.Build(
            LayoutOptions.Center,
            LayoutOptions.End,
            SpacingScale.Md,
            " uppercase ");

        Assert.Equal(
            "flex flex-col justify-self-center self-end p-[var(--spacing-md)] uppercase",
            classes);
    }

    [Fact]
    public void Unknown_padding_throws()
    {
        var padding = Assert.Throws<ArgumentOutOfRangeException>(() =>
            AbsoluteLayoutClasses.Build(
                LayoutOptions.Fill,
                LayoutOptions.Fill,
                (SpacingScale)99,
                null));

        Assert.Equal("padding", padding.ParamName);
    }

    [Fact]
    public void Flag_names_match_the_proportional_bits()
    {
        Assert.Equal(0, (int)AbsoluteLayoutFlags.None);
        Assert.Equal(1, (int)AbsoluteLayoutFlags.XProportional);
        Assert.Equal(2, (int)AbsoluteLayoutFlags.YProportional);
        Assert.Equal(4, (int)AbsoluteLayoutFlags.WidthProportional);
        Assert.Equal(8, (int)AbsoluteLayoutFlags.HeightProportional);
        Assert.Equal(
            AbsoluteLayoutFlags.XProportional | AbsoluteLayoutFlags.YProportional,
            AbsoluteLayoutFlags.PositionProportional);
        Assert.Equal(
            AbsoluteLayoutFlags.WidthProportional | AbsoluteLayoutFlags.HeightProportional,
            AbsoluteLayoutFlags.SizeProportional);
        Assert.Equal(
            AbsoluteLayoutFlags.XProportional
                | AbsoluteLayoutFlags.YProportional
                | AbsoluteLayoutFlags.WidthProportional
                | AbsoluteLayoutFlags.HeightProportional,
            AbsoluteLayoutFlags.All);
        Assert.True(AbsoluteLayoutFlags.All.HasFlag(AbsoluteLayoutFlags.SizeProportional));
    }

    [Fact]
    public void Default_bounds_pin_the_child_at_the_origin()
    {
        Assert.Equal(
            "position: absolute; left: 0px; top: 0px;",
            AbsoluteLayoutPlacement.Style(null, AbsoluteLayoutFlags.None, true));
        Assert.Equal(
            "position: absolute; left: 0px; top: 0px;",
            AbsoluteLayoutPlacement.Style("  ", AbsoluteLayoutFlags.None, true));
    }

    [Fact]
    public void Lengths_map_to_pixels()
    {
        Assert.Equal(
            "position: absolute; left: 16px; top: 24px; width: 48px; height: 32px;",
            AbsoluteLayoutPlacement.Style("16, 24, 48, 32", AbsoluteLayoutFlags.None, true));
        Assert.Equal(
            "position: absolute; left: -4px; top: 0px; width: 12px; height: 8px;",
            AbsoluteLayoutPlacement.Style("-4 0, 12,8", AbsoluteLayoutFlags.None, true));
    }

    [Fact]
    public void Proportional_sides_use_the_parent_fraction()
    {
        Assert.Equal(
            "position: absolute; left: calc(0.5 * 100%); top: calc(0.5 * 100%); transform: translate(calc(0.5 * -100%), calc(0.5 * -100%));",
            AbsoluteLayoutPlacement.Style("0.5, 0.5, Auto, Auto", AbsoluteLayoutFlags.PositionProportional, true));
        Assert.Equal(
            "position: absolute; left: calc(0 * 100%); top: calc(0 * 100%); width: calc(0.5 * 100%); height: calc(0.5 * 100%);",
            AbsoluteLayoutPlacement.Style("0, 0, 0.5, 0.5", AbsoluteLayoutFlags.All, true));
        Assert.Equal(
            "position: absolute; left: calc(1 * 100%); top: 8px; width: 40px; height: 24px; transform: translateX(calc(1 * -100%));",
            AbsoluteLayoutPlacement.Style("1, 8, 40, 24", AbsoluteLayoutFlags.XProportional, true));
        Assert.Equal(
            "position: absolute; left: 8px; top: calc(1 * 100%); width: 40px; height: 24px; transform: translateY(calc(1 * -100%));",
            AbsoluteLayoutPlacement.Style("8, 1, 40, 24", AbsoluteLayoutFlags.YProportional, true));
        Assert.Equal(
            "position: absolute; left: 8px; top: 8px; width: calc(0.5 * 100%); height: 24px;",
            AbsoluteLayoutPlacement.Style("8, 8, 0.5, 24", AbsoluteLayoutFlags.WidthProportional, true));
        Assert.Equal(
            "position: absolute; left: 8px; top: 8px; width: 40px; height: calc(0.5 * 100%);",
            AbsoluteLayoutPlacement.Style("8, 8, 40, 0.5", AbsoluteLayoutFlags.HeightProportional, true));
        Assert.Equal(
            "position: absolute; left: 8px; top: 8px; width: calc(0.5 * 100%); height: calc(0.5 * 100%);",
            AbsoluteLayoutPlacement.Style("8 8 0.5 0.5", AbsoluteLayoutFlags.SizeProportional, true));
    }

    [Fact]
    public void Auto_keeps_the_child_size()
    {
        Assert.Equal(
            "position: absolute; left: 0px; top: 0px;",
            AbsoluteLayoutPlacement.Style("0, 0, Auto, Auto", AbsoluteLayoutFlags.None, true));
    }

    [Fact]
    public void Bounds_outside_the_layout_are_ignored()
    {
        Assert.Null(AbsoluteLayoutPlacement.Style("nope", AbsoluteLayoutFlags.All, false));
        Assert.Null(AbsoluteLayoutPlacement.Style(null, AbsoluteLayoutFlags.None, false));
    }

    [Theory]
    [InlineData("1, 2, 3")]
    [InlineData("1, 2, 3, 4, 5")]
    [InlineData(",")]
    public void A_bounds_list_has_four_sides(string bounds)
    {
        var error = Assert.Throws<ArgumentException>(() =>
            AbsoluteLayoutPlacement.Style(bounds, AbsoluteLayoutFlags.None, true));

        Assert.Equal("absoluteLayoutBounds", error.ParamName);
        Assert.StartsWith("Bounds are x, y, width, and height.", error.Message);
    }

    [Theory]
    [InlineData("auto, 0, 1, 1")]
    [InlineData("NaN, 0, 1, 1")]
    [InlineData("Infinity, 0, 1, 1")]
    public void A_side_is_a_number_or_Auto(string bounds)
    {
        var error = Assert.Throws<ArgumentException>(() =>
            AbsoluteLayoutPlacement.Style(bounds, AbsoluteLayoutFlags.None, true));

        Assert.Equal("absoluteLayoutBounds", error.ParamName);
        Assert.StartsWith("Bounds are numbers or Auto.", error.Message);
    }

    [Fact]
    public void Auto_is_for_width_or_height()
    {
        var error = Assert.Throws<ArgumentException>(() =>
            AbsoluteLayoutPlacement.Style("Auto, 0, 10, 10", AbsoluteLayoutFlags.None, true));

        Assert.Equal("absoluteLayoutBounds", error.ParamName);
        Assert.StartsWith("Auto is for width or height.", error.Message);
    }

    [Theory]
    [InlineData("0, 0, Auto, 10", AbsoluteLayoutFlags.WidthProportional)]
    [InlineData("0, 0, 10, 1.5", AbsoluteLayoutFlags.HeightProportional)]
    [InlineData("0, -0.1, 10, 10", AbsoluteLayoutFlags.YProportional)]
    public void A_proportional_side_is_a_fraction(string bounds, AbsoluteLayoutFlags flags)
    {
        var error = Assert.Throws<ArgumentException>(() =>
            AbsoluteLayoutPlacement.Style(bounds, flags, true));

        Assert.Equal("absoluteLayoutBounds", error.ParamName);
        Assert.StartsWith("A proportional side is a fraction from 0 to 1.", error.Message);
    }
}
