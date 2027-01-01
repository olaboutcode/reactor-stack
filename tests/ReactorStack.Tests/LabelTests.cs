using ReactorStack.Primitives;
using ReactorStack.Controls.Label;
using ReactorStack.Theme;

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

    [Fact]
    public void Unset_decoration_and_line_height_write_nothing() =>
        Assert.Null(LabelClasses.Style(null, null));

    [Theory]
    [InlineData(TextDecorations.None, "text-decoration-line: none;")]
    [InlineData(TextDecorations.Underline, "text-decoration-line: underline;")]
    [InlineData(TextDecorations.Strikethrough, "text-decoration-line: line-through;")]
    [InlineData(TextDecorations.Underline | TextDecorations.Strikethrough, "text-decoration-line: underline line-through;")]
    public void Text_decorations_set_the_line(TextDecorations decorations, string expected) =>
        Assert.Equal(expected, LabelClasses.Style(decorations, null));

    [Fact]
    public void Unknown_decoration_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LabelClasses.Style((TextDecorations)4, null));

    [Theory]
    [InlineData(1, "line-height: 1;")]
    [InlineData(1.5, "line-height: 1.5;")]
    [InlineData(2, "line-height: 2;")]
    public void Line_height_is_a_multiplier(double lineHeight, string expected) =>
        Assert.Equal(expected, LabelClasses.Style(null, lineHeight));

    [Fact]
    public void Decoration_and_line_height_share_one_style() =>
        Assert.Equal(
            "text-decoration-line: underline; line-height: 1.5;",
            LabelClasses.Style(TextDecorations.Underline, 1.5));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Line_height_must_be_greater_than_zero(double lineHeight) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => LabelClasses.Style(null, lineHeight));

    [Theory]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Md, "p-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_is_a_theme_step_on_every_side(SpacingScale padding, string token)
    {
        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null, false, false, padding);

        Assert.Contains($" {token} ", $" {classes} ");
        Assert.Contains(" text-base ", $" {classes} ");
    }

    [Fact]
    public void Padding_none_adds_no_class()
    {
        var classes = LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null, false, false, SpacingScale.None);

        Assert.DoesNotContain(" p-[var(--spacing-", classes);
    }

    [Fact]
    public void Padding_outside_the_scale_throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LabelClasses.Build(LayoutOptions.Fill, LayoutOptions.Fill, null, null, false, false, (SpacingScale)42));
}
