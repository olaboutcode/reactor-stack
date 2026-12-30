using ReactorStack.Primitives;
using ReactorStack.Controls.Switch;

namespace ReactorStack.Tests;

public sealed class SwitchTests
{
    [Fact]
    public void Default_is_a_switch_in_the_theme_primary()
    {
        var classes = SwitchClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, true, null);

        Assert.Equal("switch", SwitchClasses.Role);
        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center gap-[var(--spacing-sm)] min-w-0 w-full text-sm text-[hsl(var(--foreground))] cursor-pointer",
            classes);
        Assert.Contains("peer sr-only", SwitchClasses.Input);
        Assert.Contains("peer-checked:bg-[hsl(var(--primary))]", SwitchClasses.Track);
        Assert.Contains("peer-checked:translate-x-5", SwitchClasses.Thumb);
    }

    [Fact]
    public void Disabled_fades_and_blocks_the_pointer()
    {
        var classes = SwitchClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, false, null);

        Assert.Contains("cursor-not-allowed opacity-50", classes);
        Assert.DoesNotContain("cursor-pointer", classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = SwitchClasses.Build(LayoutOptions.Center, LayoutOptions.End, true, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Colors_paint_the_track_and_the_knob()
    {
        Assert.Equal(SwitchClasses.Track, SwitchClasses.Rail(null, "  "));
        Assert.Equal(SwitchClasses.Thumb, SwitchClasses.Knob("  "));
        Assert.Null(SwitchClasses.Paint(null, null, "  ", null));

        var on = SwitchClasses.Rail("#b45309", null);
        var off = SwitchClasses.Rail(null, "#0f766e");
        var knob = SwitchClasses.Knob(" #fef3c7 ");

        Assert.Contains("bg-[hsl(var(--muted))]", on);
        Assert.Contains("peer-checked:bg-[var(--switch-on)]", on);
        Assert.Contains("bg-[var(--switch-off)]", off);
        Assert.Contains("peer-checked:bg-[hsl(var(--primary))]", off);
        Assert.Contains("bg-[var(--switch-thumb)]", knob);
        Assert.Contains("border-[hsl(var(--border))]", knob);
        Assert.Equal(
            "opacity: 1; --switch-on: #b45309; --switch-off: #0f766e; --switch-thumb: #fef3c7;",
            SwitchClasses.Paint("opacity: 1;", " #b45309 ", " #0f766e ", " #fef3c7 "));
    }

    [Theory]
    [InlineData("red!important")]
    [InlineData("red;")]
    public void On_color_rejects_a_value_that_is_not_a_css_color(string color)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => SwitchClasses.Rail(color, null));

        Assert.Equal("onColor", error.ParamName);
    }

    [Fact]
    public void Off_color_and_thumb_color_reject_a_value_that_is_not_a_css_color()
    {
        var off = Assert.Throws<ArgumentOutOfRangeException>(() => SwitchClasses.Rail(null, "red}"));
        var thumb = Assert.Throws<ArgumentOutOfRangeException>(() => SwitchClasses.Knob("red{"));

        Assert.Equal("offColor", off.ParamName);
        Assert.Equal("thumbColor", thumb.ParamName);
    }
}
