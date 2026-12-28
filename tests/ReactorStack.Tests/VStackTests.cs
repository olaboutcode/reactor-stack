using ReactorStack.Layout.VStack;

namespace ReactorStack.Tests;

public sealed class VStackTests
{
    [Fact]
    public void Default_fills_both_axes_in_its_parent()
    {
        var classes = StackClasses.Column(
            StackSpacing.None,
            StackAlignment.Fill,
            StackAlignment.Fill,
            StackSpacing.None,
            null);

        Assert.Equal("grid grid-flow-row grid-cols-1 justify-self-stretch self-stretch", classes);
    }

    [Fact]
    public void Spacing_alignment_padding_and_class_map_to_theme_variables()
    {
        var classes = StackClasses.Column(
            StackSpacing.Md,
            StackAlignment.Center,
            StackAlignment.End,
            StackSpacing.Sm,
            " w-full ");

        Assert.Equal(
            "grid grid-flow-row grid-cols-1 justify-self-center self-end gap-[var(--spacing-md)] p-[var(--spacing-sm)] w-full",
            classes);
    }

    [Theory]
    [InlineData(StackSpacing.Xs, "gap-[var(--spacing-xs)]")]
    [InlineData(StackSpacing.Sm, "gap-[var(--spacing-sm)]")]
    [InlineData(StackSpacing.Lg, "gap-[var(--spacing-lg)]")]
    [InlineData(StackSpacing.Xl, "gap-[var(--spacing-xl)]")]
    public void Spacing_reads_the_matching_theme_step(StackSpacing spacing, string expected)
    {
        var classes = StackClasses.Column(spacing, StackAlignment.Fill, StackAlignment.Fill, StackSpacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(StackAlignment.Start, "justify-self-start")]
    [InlineData(StackAlignment.Center, "justify-self-center")]
    [InlineData(StackAlignment.End, "justify-self-end")]
    [InlineData(StackAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_stack_in_its_parent(StackAlignment alignment, string expected)
    {
        var classes = StackClasses.Column(StackSpacing.None, alignment, StackAlignment.Fill, StackSpacing.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("items-", classes);
    }

    [Theory]
    [InlineData(StackAlignment.Start, " self-start")]
    [InlineData(StackAlignment.Center, " self-center")]
    [InlineData(StackAlignment.End, " self-end")]
    [InlineData(StackAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_stack_in_its_parent(StackAlignment alignment, string expected)
    {
        var classes = StackClasses.Column(StackSpacing.None, StackAlignment.Fill, alignment, StackSpacing.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("h-full", classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Column((StackSpacing)99, StackAlignment.Fill, StackAlignment.Fill, StackSpacing.None, null));
    }

    [Fact]
    public void Unknown_alignment_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Column(StackSpacing.None, (StackAlignment)99, StackAlignment.Fill, StackSpacing.None, null));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Column(StackSpacing.None, StackAlignment.Fill, (StackAlignment)99, StackSpacing.None, null));
    }
}
