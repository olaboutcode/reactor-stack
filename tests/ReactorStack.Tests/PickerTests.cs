using ReactorStack.Primitives;
using ReactorStack.Controls.Picker;

namespace ReactorStack.Tests;

public sealed class PickerTests
{
    [Fact]
    public void Default_is_a_closed_field_in_the_theme()
    {
        var classes = PickerClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, false);

        Assert.Equal(
            "relative isolate justify-self-stretch self-stretch min-w-0 w-full max-w-full",
            classes);
        Assert.Contains(" border-[hsl(var(--border))] ", $" {PickerClasses.Trigger()} ");
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {PickerClasses.Trigger()} ");
        Assert.Contains(" focus-visible:outline-[hsl(var(--primary))] ", $" {PickerClasses.Trigger()} ");
        var menu = PickerClasses.Menu(false, true, LayoutAlignment.Fill);
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {menu} ");
        Assert.Contains(" top-full ", $" {menu} ");
        Assert.Contains(" left-0 ", $" {menu} ");
        Assert.Contains(" w-max ", $" {menu} ");
        Assert.Contains(" min-w-full ", $" {menu} ");
        Assert.DoesNotContain(" w-full ", $" {menu} ");
        Assert.DoesNotContain(" invisible ", $" {menu} ");
        Assert.Contains(" text-[hsl(var(--muted-foreground))] ", $" {PickerClasses.Ink(true)} ");
        Assert.Contains(" text-[hsl(var(--foreground))] ", $" {PickerClasses.Ink(false)} ");
        Assert.Contains(" col-start-1 ", $" {PickerClasses.Ink(true)} ");
        Assert.Contains(" invisible ", $" {PickerClasses.Sizer} ");
        Assert.Contains(" whitespace-nowrap ", $" {PickerClasses.Sizer} ");
        Assert.Contains(" bg-[hsl(var(--muted))] ", $" {PickerClasses.Row(true)} ");
        Assert.DoesNotContain(" bg-[hsl(var(--muted))] ", $" {PickerClasses.Row(false)} ");
        Assert.Contains(" text-[hsl(var(--primary))] ", $" {PickerClasses.Mark} ");
        Assert.Contains("rotate-180", PickerClasses.Chevron(true));
        Assert.DoesNotContain("rotate-180", PickerClasses.Chevron(false));
        Assert.Equal("-1", PickerClasses.None);
        Assert.Empty(PickerClasses.Items(null));
        Assert.Equal("-1", PickerClasses.Value(-1, 0));
        Assert.True(PickerClasses.Prompt(-1));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = PickerClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ", true);

        Assert.Contains(" z-50 ", $" {classes} ");
        Assert.Contains(" justify-self-center self-end ", $" {classes} ");
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Items_and_title_keep_the_caller_text()
    {
        IReadOnlyList<string> items = ["Red", "Green"];

        Assert.Same(items, PickerClasses.Items(items));
        Assert.Equal(string.Empty, PickerClasses.Title(null));
        Assert.Equal(string.Empty, PickerClasses.Title("  "));
        Assert.Equal("Color", PickerClasses.Title(" Color "));
        Assert.Equal("Color", PickerClasses.Text(-1, items, " Color "));
        Assert.Equal("Red", PickerClasses.Text(0, items, "Color"));
        Assert.False(PickerClasses.Prompt(0));
    }

    [Fact]
    public void Selected_index_is_an_item_or_none()
    {
        Assert.Equal("0", PickerClasses.Value(0, 3));
        Assert.Equal("2", PickerClasses.Value(2, 3));

        var below = Assert.Throws<ArgumentOutOfRangeException>(() => PickerClasses.Value(-2, 3));
        Assert.Equal("selectedIndex", below.ParamName);

        var above = Assert.Throws<ArgumentOutOfRangeException>(() => PickerClasses.Value(3, 3));
        Assert.Equal("selectedIndex", above.ParamName);

        var empty = Assert.Throws<ArgumentOutOfRangeException>(() => PickerClasses.Value(0, 0));
        Assert.Equal("selectedIndex", empty.ParamName);
    }

    [Fact]
    public void Next_index_comes_from_the_event()
    {
        Assert.Equal(1, PickerClasses.Next("1", -1, 3));
        Assert.Equal(2, PickerClasses.Next(2, -1, 3));
        Assert.Null(PickerClasses.Next("1", 1, 3));
        Assert.Null(PickerClasses.Next("-1", -1, 3));
        Assert.Null(PickerClasses.Next("9", -1, 3));
        Assert.Null(PickerClasses.Next("nope", -1, 3));
        Assert.Null(PickerClasses.Next(null, -1, 3));
    }

    [Fact]
    public void Arrow_keys_move_within_the_list()
    {
        Assert.Equal(-1, PickerClasses.Move(0, 0, 1));
        Assert.Equal(0, PickerClasses.Move(-1, 3, 1));
        Assert.Equal(2, PickerClasses.Move(-1, 3, -1));
        Assert.Equal(1, PickerClasses.Move(0, 3, 1));
        Assert.Equal(2, PickerClasses.Move(2, 3, 1));
        Assert.Equal(0, PickerClasses.Move(0, 3, -1));
    }

    [Fact]
    public void List_opens_above_when_the_space_below_is_smaller()
    {
        var above = PickerClasses.Menu(true, false, LayoutAlignment.End);

        Assert.Contains(" bottom-full ", $" {above} ");
        Assert.Contains(" right-0 ", $" {above} ");
        Assert.Contains(" invisible ", $" {above} ");
        Assert.DoesNotContain(" top-full ", $" {above} ");
        Assert.DoesNotContain(" left-0 ", $" {above} ");
        Assert.False(PickerClasses.OpensUp(100, 500, 40, 800));
        Assert.True(PickerClasses.OpensUp(400, 700, 120, 760));
        Assert.False(PickerClasses.OpensUp(40, 100, 120, 760));
        Assert.False(PickerClasses.OpensUp(50, 700, 200, 760));
        Assert.Equal(92, PickerClasses.Limit(100, 500, 600, false));
        Assert.Equal(92, PickerClasses.Limit(100, 500, 600, true));
        Assert.Equal(0, PickerClasses.Limit(4, 590, 600, true));
        Assert.Equal("max-height: 92px", PickerClasses.LimitStyle(92));
        Assert.Null(PickerClasses.LimitStyle(0));
    }
}
