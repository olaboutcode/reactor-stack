using ReactorStack.Primitives;
using ReactorStack.Layout.VStack;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class VStackTests
{
    [Fact]
    public void Default_fills_both_axes_in_its_parent()
    {
        var classes = StackClasses.Column(
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            SpacingScale.None,
            null);

        Assert.Equal("grid grid-flow-row grid-cols-1 justify-self-stretch self-stretch", classes);
    }

    [Fact]
    public void Spacing_alignment_padding_and_class_map_to_theme_variables()
    {
        var classes = StackClasses.Column(
            SpacingScale.Md,
            LayoutOptions.Center,
            LayoutOptions.End,
            SpacingScale.Sm,
            " w-full ");

        Assert.Equal(
            "grid grid-flow-row grid-cols-1 justify-self-center self-end gap-[var(--spacing-md)] p-[var(--spacing-sm)] w-full",
            classes);
    }

    [Theory]
    [InlineData(SpacingScale.Xs, "gap-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "gap-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Lg, "gap-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "gap-[var(--spacing-xl)]")]
    public void Spacing_reads_the_matching_theme_step(SpacingScale spacing, string expected)
    {
        var classes = StackClasses.Column(spacing, LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, "justify-self-start")]
    [InlineData(LayoutAlignment.Center, "justify-self-center")]
    [InlineData(LayoutAlignment.End, "justify-self-end")]
    [InlineData(LayoutAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_stack_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = StackClasses.Column(SpacingScale.None, new LayoutOptions(alignment, false), LayoutOptions.Fill, SpacingScale.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("items-", classes);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, " self-start")]
    [InlineData(LayoutAlignment.Center, " self-center")]
    [InlineData(LayoutAlignment.End, " self-end")]
    [InlineData(LayoutAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_stack_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = StackClasses.Column(SpacingScale.None, LayoutOptions.Fill, new LayoutOptions(alignment, false), SpacingScale.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("h-full", classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Column((SpacingScale)99, LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null));
    }

    [Fact]
    public void Expands_does_not_change_the_stack_classes()
    {
        var expands = new LayoutOptions(LayoutAlignment.Center, true);
        var classes = StackClasses.Column(SpacingScale.None, expands, LayoutOptions.Fill, SpacingScale.None, null);

        Assert.Contains("justify-self-center", classes);
        Assert.Contains(" self-stretch", classes);
    }
}
