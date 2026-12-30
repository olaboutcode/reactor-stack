using ReactorStack.Controls.Picker;

namespace ReactorStack.Tests;

public sealed class PickerTests
{
    [Fact]
    public void Default_is_a_closed_field_in_the_theme()
    {
        Assert.Contains(" border-[hsl(var(--border))] ", $" {PickerClasses.Trigger()} ");
        Assert.Contains(" bg-[hsl(var(--background))] ", $" {PickerClasses.Trigger()} ");
        Assert.Contains(" focus-visible:outline-[hsl(var(--primary))] ", $" {PickerClasses.Trigger()} ");
        Assert.Contains(" text-[hsl(var(--muted-foreground))] ", $" {PickerClasses.Ink(true)} ");
        Assert.Contains(" text-[hsl(var(--foreground))] ", $" {PickerClasses.Ink(false)} ");
        Assert.Contains(" col-start-1 ", $" {PickerClasses.Ink(true)} ");
        Assert.Contains(" invisible ", $" {PickerClasses.Sizer} ");
        Assert.Contains(" whitespace-nowrap ", $" {PickerClasses.Sizer} ");
        Assert.Contains(" w-full ", $" {PickerClasses.List} ");
        Assert.Contains(" w-full ", $" {PickerClasses.Row(true)} ");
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
    public void Horizontal_text_alignment_lets_the_text_grid_fill_the_button()
    {
        Assert.Equal("grid min-w-0", PickerClasses.Grid(false));
        Assert.Equal("grid min-w-0 flex-1 grid-cols-1", PickerClasses.Grid(true));
    }

    [Fact]
    public void Title_color_paints_only_the_prompt()
    {
        Assert.Equal("color: #b45309;", PickerClasses.PromptColor(" #b45309 ", true));
        Assert.Null(PickerClasses.PromptColor("#b45309", false));
        Assert.Null(PickerClasses.PromptColor("  ", true));
        Assert.Null(PickerClasses.PromptColor(null, true));

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => PickerClasses.PromptColor("red!important", true));

        Assert.Equal("color", error.ParamName);
    }
}
