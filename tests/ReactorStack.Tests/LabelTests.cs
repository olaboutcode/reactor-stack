using ReactorStack.Primitives;
using ReactorStack.Controls.Label;

namespace ReactorStack.Tests;

public sealed class LabelTests
{
    [Fact]
    public void Default_is_a_paragraph_in_the_theme_foreground()
    {
        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null);

        Assert.Equal("p", LabelClasses.Tag(null));
        Assert.Equal(
            "justify-self-stretch self-stretch block min-w-0 w-full m-0 whitespace-pre-wrap break-words text-base text-[hsl(var(--foreground))]",
            classes);
    }

    [Fact]
    public void Heading_renders_h1_through_h6()
    {
        Assert.Equal("h1", LabelClasses.Tag(1));
        Assert.Equal("h6", LabelClasses.Tag(6));

        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, 1, null);

        Assert.Contains("text-3xl font-semibold tracking-tight", classes);
        Assert.Contains("text-[hsl(var(--foreground))]", classes);
    }

    [Fact]
    public void Alignment_and_class_are_appended()
    {
        var classes = LabelClasses.Build(LayoutOptions.Center, LayoutOptions.End, null, " uppercase ");

        Assert.StartsWith("justify-self-center self-end ", classes);
        Assert.Contains(" w-fit ", $" {classes} ");
        Assert.DoesNotContain(" w-full ", $" {classes} ");
        Assert.EndsWith("uppercase", classes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(-1)]
    public void Heading_outside_1_through_6_throws(int heading) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LabelClasses.Tag(heading));
}
