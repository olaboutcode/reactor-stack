using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class ViewTests
{
    [Fact]
    public void Flowing_view_has_no_placement() => Assert.Null(Frame.Placement(null, null, 1, 1));

    [Fact]
    public void Spans_and_indexes_map_to_css_grid_lines()
    {
        Assert.Equal("grid-column: span 2;", Frame.Placement(null, null, 2, 1));
        Assert.Equal("grid-row: span 3;", Frame.Placement(null, null, 1, 3));
        Assert.Equal("grid-column: 1 / span 2;", Frame.Placement(0, null, 2, 1));
        Assert.Equal("grid-row: 2;", Frame.Placement(null, 1, 1, 1));
        Assert.Equal(
            "grid-column: 3 / span 2; grid-row: 1 / span 2;",
            Frame.Placement(2, 0, 2, 2));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    public void Invalid_cell_placement_throws(int column, int columnSpan)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Frame.Placement(column, null, columnSpan, 1));
    }

    [Fact]
    public void Requested_size_is_an_inline_style()
    {
        Assert.Null(Frame.Size(null, "  "));
        Assert.Equal("width: 4rem;", Frame.Size(" 4rem ", null));
        Assert.Equal("width: 4rem; height: 2rem;", Frame.Size("4rem", "2rem"));
    }

    [Theory]
    [InlineData("var(--spacing-md)", "width: var(--spacing-md);")]
    [InlineData(" 10vh ", "width: 10vh;")]
    [InlineData("2.5rem", "width: 2.5rem;")]
    public void Requested_width_keeps_a_css_length(string width, string style) =>
        Assert.Equal(style, Frame.Size(width, null));

    [Fact]
    public void Requested_height_keeps_a_css_length() =>
        Assert.Equal("height: 10cqh;", Frame.Size(null, "10cqh"));

    [Theory]
    [InlineData("0")]
    [InlineData("40")]
    [InlineData("nope")]
    [InlineData("4rem;color:red")]
    [InlineData("-4px")]
    public void Width_must_be_a_css_length(string width)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Frame.Size(width, null));
        Assert.Equal("width", error.ParamName);
        Assert.Contains("Width is not a CSS length.", error.Message);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("40")]
    [InlineData("nope")]
    [InlineData("4rem;color:red")]
    [InlineData("-4px")]
    public void Height_must_be_a_css_length(string height)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Frame.Size(null, height));
        Assert.Equal("height", error.ParamName);
        Assert.Contains("Height is not a CSS length.", error.Message);
    }

    [Fact]
    public void Invalid_size_reports_the_original_value()
    {
        var width = Assert.Throws<ArgumentOutOfRangeException>(() => Frame.Size("  40 ", "4rem"));
        Assert.Equal("width", width.ParamName);
        Assert.Equal("  40 ", width.ActualValue);

        var height = Assert.Throws<ArgumentOutOfRangeException>(() => Frame.Size("4rem", "  0 "));
        Assert.Equal("height", height.ParamName);
        Assert.Equal("  0 ", height.ActualValue);
    }

    [Fact]
    public void Default_surface_writes_nothing() =>
        Assert.Null(Frame.Surface(null, null, null, true, null, SpacingScale.None, false, 0, 0, 0, 1, null, null, false));

    [Fact]
    public void Opacity_is_a_fraction()
    {
        Assert.Equal("opacity: 0.4;", Surface(opacity: 0.4));
        Assert.Equal("opacity: 0;", Surface(opacity: 0));
        Assert.Equal("opacity: 1;", Surface(opacity: 1));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Opacity_outside_0_to_1_throws(double opacity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(opacity: opacity));

    [Fact]
    public void Background_replaces_background_color()
    {
        Assert.Equal("background-color: #b45309;", Surface(backgroundColor: " #b45309 "));
        Assert.Equal("background: linear-gradient(to right, red, blue);", Surface(backgroundColor: "red", background: "linear-gradient(to right, red, blue)"));
        Assert.Null(Surface(backgroundColor: "  ", background: " "));
    }

    [Theory]
    [InlineData("red;")]
    [InlineData("red!important")]
    public void Background_color_must_be_a_css_color(string color) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(backgroundColor: color));

    [Fact]
    public void Background_must_be_a_css_color_or_gradient() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(background: "red;"));

    [Fact]
    public void Hidden_view_leaves_the_layout() =>
        Assert.Equal("display: none;", Surface(visible: false));

    [Fact]
    public void Z_index_and_margin_and_pointer_events_are_inline()
    {
        Assert.Equal("z-index: 0;", Surface(zIndex: 0));
        Assert.Equal("z-index: -2;", Surface(zIndex: -2));
        Assert.Equal("margin: var(--spacing-xs);", Surface(margin: SpacingScale.Xs));
        Assert.Equal("margin: var(--spacing-sm);", Surface(margin: SpacingScale.Sm));
        Assert.Equal("margin: var(--spacing-md);", Surface(margin: SpacingScale.Md));
        Assert.Equal("margin: var(--spacing-lg);", Surface(margin: SpacingScale.Lg));
        Assert.Equal("margin: var(--spacing-xl);", Surface(margin: SpacingScale.Xl));
        Assert.Equal("pointer-events: none;", Surface(inputTransparent: true));
        Assert.Equal("overflow: hidden;", Surface(clip: true));
    }

    [Fact]
    public void Margin_must_be_a_theme_step() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(margin: (SpacingScale)42));

    [Fact]
    public void Margin_can_set_one_axis_or_one_side()
    {
        Assert.Equal(
            "margin: 0 var(--spacing-lg) 0 var(--spacing-lg);",
            Surface(margin: Thickness.Horizontal(SpacingScale.Lg)));
        Assert.Equal(
            "margin: var(--spacing-md) 0 var(--spacing-md) 0;",
            Surface(margin: Thickness.Vertical(SpacingScale.Md)));
        Assert.Equal(
            "margin: 0 var(--spacing-sm) 0 0;",
            Surface(margin: Thickness.Only(right: SpacingScale.Sm)));
        Assert.Equal(
            "margin: var(--spacing-sm) var(--spacing-lg) var(--spacing-sm) var(--spacing-lg);",
            Surface(margin: Thickness.From(SpacingScale.Lg, SpacingScale.Sm)));
    }

    [Fact]
    public void Transform_is_translate_then_rotate_then_scale()
    {
        Assert.Equal(
            "transform: translate(0px, 12px) rotate(0deg) scale(1, 1);",
            Surface(translationY: 12));
        Assert.Equal(
            "transform: translate(4px, 0px) rotate(-8deg) scale(2, 0.5);",
            Surface(translationX: 4, rotation: -8, scaleX: 2, scaleY: 0.5));
        Assert.Equal(
            "transform: translate(0px, 0px) rotate(0deg) scale(1.5, 1.5);",
            Surface(scale: 1.5));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.NegativeInfinity)]
    public void Transform_must_be_finite(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(translationX: value));
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(translationY: value));
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(rotation: value));
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(scale: value));
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(scaleX: value));
        Assert.Throws<ArgumentOutOfRangeException>(() => Surface(scaleY: value));
    }

    [Fact]
    public void Flow_direction_sets_dir()
    {
        Assert.Null(Frame.Direction(FlowDirection.MatchParent));
        Assert.Equal("ltr", Frame.Direction(FlowDirection.LeftToRight));
        Assert.Equal("rtl", Frame.Direction(FlowDirection.RightToLeft));
        Assert.Throws<ArgumentOutOfRangeException>(() => Frame.Direction((FlowDirection)9));
    }

    private static string? Surface(
        double? opacity = null,
        string? backgroundColor = null,
        string? background = null,
        bool visible = true,
        int? zIndex = null,
        Thickness margin = default,
        bool inputTransparent = false,
        double translationX = 0,
        double translationY = 0,
        double rotation = 0,
        double scale = 1,
        double? scaleX = null,
        double? scaleY = null,
        bool clip = false) =>
        Frame.Surface(
            opacity,
            backgroundColor,
            background,
            visible,
            zIndex,
            margin,
            inputTransparent,
            translationX,
            translationY,
            rotation,
            scale,
            scaleX,
            scaleY,
            clip);
}
