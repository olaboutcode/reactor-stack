using ReactorStack.Layout.VStack;

namespace ReactorStack.Tests;

public sealed class VStackTests
{
    [Fact]
    public void Default_is_a_stretched_column_without_gap_or_padding()
    {
        var classes = StackClasses.Column(StackSpacing.None, StackAlignment.Stretch, StackSpacing.None, null);

        Assert.Equal("flex flex-col items-stretch", classes);
    }

    [Fact]
    public void Spacing_alignment_padding_and_class_map_to_theme_variables()
    {
        var classes = StackClasses.Column(StackSpacing.Md, StackAlignment.Center, StackSpacing.Sm, " w-full ");

        Assert.Equal(
            "flex flex-col gap-[var(--spacing-md)] items-center p-[var(--spacing-sm)] w-full",
            classes);
    }

    [Theory]
    [InlineData(StackSpacing.Xs, "gap-[var(--spacing-xs)]")]
    [InlineData(StackSpacing.Sm, "gap-[var(--spacing-sm)]")]
    [InlineData(StackSpacing.Lg, "gap-[var(--spacing-lg)]")]
    [InlineData(StackSpacing.Xl, "gap-[var(--spacing-xl)]")]
    public void Spacing_reads_the_matching_theme_step(StackSpacing spacing, string expected)
    {
        var classes = StackClasses.Column(spacing, StackAlignment.Start, StackSpacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            StackClasses.Column((StackSpacing)99, StackAlignment.Start, StackSpacing.None, null));
    }
}
