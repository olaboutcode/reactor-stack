using ReactorStack.Primitives;
using ReactorStack.Controls.Picker;

namespace ReactorStack.Tests;

public sealed class PickerTests
{
    [Fact]
    public void Default_is_a_native_select_in_the_theme_field()
    {
        var classes = PickerClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 w-full max-w-full rounded-[var(--radius)] border border-[hsl(var(--border))] bg-[hsl(var(--background))] px-[var(--spacing-md)] py-[var(--spacing-sm)] text-sm text-[hsl(var(--foreground))] focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-[hsl(var(--primary))] disabled:cursor-not-allowed disabled:opacity-50",
            classes);
        Assert.Equal("-1", PickerClasses.None);
        Assert.Empty(PickerClasses.Items(null));
        Assert.Equal("-1", PickerClasses.Value(-1, 0));
        Assert.True(PickerClasses.Prompt(-1));
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = PickerClasses.Build(LayoutOptions.Center, LayoutOptions.End, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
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
}
