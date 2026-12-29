using ReactorStack.Primitives;
using ReactorStack.Controls.RadioButton;

namespace ReactorStack.Tests;

public sealed class RadioButtonTests
{
    [Fact]
    public void Default_is_a_native_radio_in_the_theme_primary()
    {
        var classes = RadioButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, true, null);

        Assert.Equal(
            "justify-self-stretch self-stretch inline-flex items-center gap-[var(--spacing-sm)] min-w-0 w-full text-sm text-[hsl(var(--foreground))] cursor-pointer",
            classes);
        Assert.Contains("accent-[hsl(var(--primary))]", RadioButtonClasses.Input);
        Assert.Contains("disabled:cursor-not-allowed", RadioButtonClasses.Input);
    }

    [Fact]
    public void Disabled_fades_and_blocks_the_pointer()
    {
        var classes = RadioButtonClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, false, null);

        Assert.Contains("cursor-not-allowed opacity-50", classes);
        Assert.DoesNotContain("cursor-pointer", classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = RadioButtonClasses.Build(LayoutOptions.Center, LayoutOptions.End, true, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Fact]
    public void Name_and_value_trim_and_omit_blanks()
    {
        Assert.Null(RadioButtonClasses.Name(null));
        Assert.Null(RadioButtonClasses.Name("  "));
        Assert.Equal("color", RadioButtonClasses.Name(" color "));
        Assert.Null(RadioButtonClasses.Option(null));
        Assert.Null(RadioButtonClasses.Option("  "));
        Assert.Equal("red", RadioButtonClasses.Option(" red "));
    }

    [Fact]
    public void Next_checked_value_comes_from_the_event()
    {
        Assert.True(RadioButtonClasses.Next(true));
        Assert.False(RadioButtonClasses.Next(false));
        Assert.True(RadioButtonClasses.Next("red"));
        Assert.True(RadioButtonClasses.Next(null));
    }
}
