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
}
