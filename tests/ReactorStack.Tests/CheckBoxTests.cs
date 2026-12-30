using ReactorStack.Primitives;
using ReactorStack.Controls.CheckBox;

namespace ReactorStack.Tests;

public sealed class CheckBoxTests
{
    [Fact]
    public void Default_is_a_native_checkbox_in_the_theme_primary()
    {
        var classes = CheckBoxClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, true, null);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center gap-[var(--spacing-sm)] min-w-0 w-full text-sm text-[hsl(var(--foreground))] cursor-pointer",
            classes);
        Assert.Equal("peer sr-only", CheckBoxClasses.Input);
        Assert.Contains(" h-[1.125rem] ", $" {CheckBoxClasses.Box} ");
        Assert.Contains(" w-[1.125rem] ", $" {CheckBoxClasses.Box} ");
        Assert.Contains("peer-checked:bg-[hsl(var(--primary))]", CheckBoxClasses.Box);
        Assert.Contains("peer-checked:text-[hsl(var(--primary-foreground))]", CheckBoxClasses.Box);
        Assert.DoesNotContain("accent-[hsl(var(--primary))]", CheckBoxClasses.Box);
    }

    [Fact]
    public void Disabled_fades_and_blocks_the_pointer()
    {
        var classes = CheckBoxClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, false, null);

        Assert.Contains("cursor-not-allowed opacity-50", classes);
        Assert.DoesNotContain("cursor-pointer", classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = CheckBoxClasses.Build(LayoutOptions.Center, LayoutOptions.End, true, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Color_paints_the_checked_box_and_leaves_the_check()
    {
        Assert.Equal(CheckBoxClasses.Box, CheckBoxClasses.Square(null));
        Assert.Equal(CheckBoxClasses.Box, CheckBoxClasses.Square("  "));
        Assert.Null(CheckBoxClasses.Paint(null, "  "));

        var box = CheckBoxClasses.Square(" #b45309 ");

        Assert.Contains("peer-checked:border-[var(--check)]", box);
        Assert.Contains("peer-checked:bg-[var(--check)]", box);
        Assert.Contains("peer-checked:text-[hsl(var(--primary-foreground))]", box);
        Assert.DoesNotContain("peer-checked:bg-[hsl(var(--primary))]", box);
        Assert.Equal("opacity: 1; --check: #b45309;", CheckBoxClasses.Paint("opacity: 1;", " #b45309 "));
    }

    [Theory]
    [InlineData("red!important")]
    [InlineData("red;")]
    [InlineData("red {")]
    [InlineData("red}")]
    public void Color_rejects_a_value_that_is_not_a_css_color(string color)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => CheckBoxClasses.Square(color));

        Assert.Equal("color", error.ParamName);
    }
}
