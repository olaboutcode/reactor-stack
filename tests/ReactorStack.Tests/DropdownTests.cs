using ReactorStack.Controls.Dropdown;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class DropdownTests
{
    [Fact]
    public void Default_shell_is_closed()
    {
        var classes = DropdownClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, false);

        Assert.Equal(
            "relative isolate justify-self-stretch self-stretch min-w-0 w-full max-w-full",
            classes);
        var panel = DropdownClasses.Panel(false, true, LayoutAlignment.Fill);
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {panel} ");
        Assert.Contains(" border-[hsl(var(--border))] ", $" {panel} ");
        Assert.Contains(" top-full ", $" {panel} ");
        Assert.Contains(" left-0 ", $" {panel} ");
        Assert.Contains(" w-max ", $" {panel} ");
        Assert.Contains(" min-w-full ", $" {panel} ");
        Assert.DoesNotContain(" w-full ", $" {panel} ");
        Assert.DoesNotContain(" invisible ", $" {panel} ");
        Assert.Contains(" fixed ", $" {DropdownClasses.Backdrop} ");
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = DropdownClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ", true);

        Assert.Contains(" z-50 ", $" {classes} ");
        Assert.Contains(" justify-self-center self-end ", $" {classes} ");
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Panel_opens_above_when_the_space_below_is_smaller()
    {
        var above = DropdownClasses.Panel(true, false, LayoutAlignment.End);

        Assert.Contains(" bottom-full ", $" {above} ");
        Assert.Contains(" right-0 ", $" {above} ");
        Assert.Contains(" invisible ", $" {above} ");
        Assert.DoesNotContain(" top-full ", $" {above} ");
        Assert.DoesNotContain(" left-0 ", $" {above} ");
        Assert.False(DropdownClasses.OpensUp(100, 500, 40, 800));
        Assert.True(DropdownClasses.OpensUp(400, 700, 120, 760));
        Assert.False(DropdownClasses.OpensUp(40, 100, 120, 760));
        Assert.False(DropdownClasses.OpensUp(50, 700, 200, 760));
        Assert.Equal(92, DropdownClasses.Limit(100, 500, 600, false));
        Assert.Equal(92, DropdownClasses.Limit(100, 500, 600, true));
        Assert.Equal(0, DropdownClasses.Limit(4, 590, 600, true));
        Assert.Equal("max-height: 92px", DropdownClasses.LimitStyle(92));
        Assert.Null(DropdownClasses.LimitStyle(0));

        var fit = DropdownClasses.Panel(false, true, LayoutAlignment.Start, true);
        Assert.Contains(" w-max ", $" {fit} ");
        Assert.DoesNotContain(" min-w-full ", $" {fit} ");
    }
}
