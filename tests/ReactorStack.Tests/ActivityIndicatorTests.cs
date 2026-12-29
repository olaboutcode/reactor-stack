using ReactorStack.Controls.ActivityIndicator;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class ActivityIndicatorTests
{
    [Fact]
    public void Status_is_a_status() => Assert.Equal("status", ActivityIndicatorClasses.Status);

    [Fact]
    public void Name_is_busy() => Assert.Equal("Busy", ActivityIndicatorClasses.Label);

    [Fact]
    public void Spinner_uses_the_current_color()
    {
        Assert.Contains("motion-safe:animate-spin", ActivityIndicatorClasses.Spinner);
        Assert.Contains("border-current", ActivityIndicatorClasses.Spinner);
    }

    [Fact]
    public void Default_fills_and_reads_the_theme_primary()
    {
        var classes = ActivityIndicatorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, true);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center justify-center min-w-0 w-full max-w-full text-[hsl(var(--primary))]",
            classes);
    }

    [Fact]
    public void Stopped_uses_the_hidden_class()
    {
        var classes = ActivityIndicatorClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, false);

        Assert.Contains(" hidden ", $" {classes} ");
        Assert.DoesNotContain("inline-flex", classes);
    }

    [Fact]
    public void Alignment_fits_and_keeps_the_extra_class()
    {
        var classes = ActivityIndicatorClasses.Build(LayoutOptions.Center, LayoutOptions.End, " ring ", true);

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith(" ring", classes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Blank_color_leaves_the_theme_primary(string? color) =>
        Assert.Null(ActivityIndicatorClasses.Paint(null, color));

    [Fact]
    public void Blank_color_keeps_the_frame_style() =>
        Assert.Equal("width: 12rem;", ActivityIndicatorClasses.Paint("width: 12rem;", " "));

    [Theory]
    [InlineData(" #dc2626 ", "color: #dc2626;")]
    [InlineData("red", "color: red;")]
    [InlineData("hsl(var(--primary))", "color: hsl(var(--primary));")]
    public void Color_is_an_inline_color(string color, string expected) =>
        Assert.Equal(expected, ActivityIndicatorClasses.Paint(null, color));

    [Fact]
    public void Color_joins_the_frame_style() =>
        Assert.Equal("width: 12rem; color: #dc2626;", ActivityIndicatorClasses.Paint("width: 12rem;", "#dc2626"));

    [Fact]
    public void Unsafe_color_is_rejected()
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => ActivityIndicatorClasses.Paint(null, "red;"));

        Assert.Equal("color", error.ParamName);
    }
}
