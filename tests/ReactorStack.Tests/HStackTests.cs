using ReactorStack.Layout.HStack;

namespace ReactorStack.Tests;

public sealed class HStackTests
{
    [Fact]
    public void Default_is_a_stretched_row_without_gap_or_padding()
    {
        var classes = StackClasses.Row(StackSpacing.None, StackAlignment.Stretch, StackSpacing.None, null);

        Assert.Equal("flex flex-row items-stretch", classes);
    }

    [Fact]
    public void Spacing_alignment_padding_and_class_map_to_theme_variables()
    {
        var classes = StackClasses.Row(StackSpacing.Md, StackAlignment.Center, StackSpacing.Sm, " w-full ");

        Assert.Equal(
            "flex flex-row gap-[var(--spacing-md)] items-center p-[var(--spacing-sm)] w-full",
            classes);
    }

    [Theory]
    [InlineData(StackSpacing.Xs, "gap-[var(--spacing-xs)]")]
    [InlineData(StackSpacing.Sm, "gap-[var(--spacing-sm)]")]
    [InlineData(StackSpacing.Lg, "gap-[var(--spacing-lg)]")]
    [InlineData(StackSpacing.Xl, "gap-[var(--spacing-xl)]")]
    public void Spacing_reads_the_matching_theme_step(StackSpacing spacing, string expected)
    {
        var classes = StackClasses.Row(spacing, StackAlignment.Start, StackSpacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(StackAlignment.Start, "items-start")]
    [InlineData(StackAlignment.Center, "items-center")]
    [InlineData(StackAlignment.End, "items-end")]
    [InlineData(StackAlignment.Stretch, "items-stretch")]
    public void Vertical_alignment_sets_the_cross_axis(StackAlignment alignment, string expected)
    {
        var classes = StackClasses.Row(StackSpacing.None, alignment, StackSpacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Row((StackSpacing)99, StackAlignment.Start, StackSpacing.None, null));
    }
}
