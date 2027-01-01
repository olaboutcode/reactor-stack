using ReactorStack.Primitives;
using ReactorStack.Layout.HStack;

namespace ReactorStack.Tests;

public sealed class HStackTests
{
    [Fact]
    public void Default_fills_both_axes_in_its_parent()
    {
        var classes = StackClasses.Row(
            Spacing.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            Spacing.None,
            null);

        Assert.Equal("grid grid-flow-col grid-rows-1 justify-self-stretch self-stretch", classes);
    }

    [Fact]
    public void Spacing_alignment_padding_and_class_map_to_theme_variables()
    {
        var classes = StackClasses.Row(
            Spacing.Md,
            LayoutOptions.End,
            LayoutOptions.Center,
            Spacing.Sm,
            " w-full ");

        Assert.Equal(
            "grid grid-flow-col grid-rows-1 justify-self-end self-center gap-[var(--spacing-md)] p-[var(--spacing-sm)] w-full",
            classes);
    }

    [Theory]
    [InlineData(Spacing.Xs, "gap-[var(--spacing-xs)]")]
    [InlineData(Spacing.Sm, "gap-[var(--spacing-sm)]")]
    [InlineData(Spacing.Lg, "gap-[var(--spacing-lg)]")]
    [InlineData(Spacing.Xl, "gap-[var(--spacing-xl)]")]
    public void Spacing_reads_the_matching_theme_step(Spacing spacing, string expected)
    {
        var classes = StackClasses.Row(spacing, LayoutOptions.Fill, LayoutOptions.Fill, Spacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, "justify-self-start")]
    [InlineData(LayoutAlignment.Center, "justify-self-center")]
    [InlineData(LayoutAlignment.End, "justify-self-end")]
    [InlineData(LayoutAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_stack_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = StackClasses.Row(Spacing.None, new LayoutOptions(alignment, false), LayoutOptions.Fill, Spacing.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("w-full", classes);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, " self-start")]
    [InlineData(LayoutAlignment.Center, " self-center")]
    [InlineData(LayoutAlignment.End, " self-end")]
    [InlineData(LayoutAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_stack_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = StackClasses.Row(Spacing.None, LayoutOptions.Fill, new LayoutOptions(alignment, false), Spacing.None, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("items-", classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Row((Spacing)99, LayoutOptions.Fill, LayoutOptions.Fill, Spacing.None, null));
    }

    [Fact]
    public void Expands_does_not_change_the_stack_classes()
    {
        var expands = new LayoutOptions(LayoutAlignment.End, true);
        var classes = StackClasses.Row(Spacing.None, LayoutOptions.Fill, expands, Spacing.None, null);

        Assert.Contains("justify-self-stretch", classes);
        Assert.Contains(" self-end", classes);
    }
}
