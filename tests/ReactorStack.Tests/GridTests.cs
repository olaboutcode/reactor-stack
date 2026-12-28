using ReactorStack.Layout.Grid;

namespace ReactorStack.Tests;

public sealed class GridTests
{
    [Fact]
    public void Default_is_one_column_without_gaps()
    {
        var classes = GridClasses.Build(1, GridSpacing.None, GridSpacing.None, null);

        Assert.Equal("grid grid-cols-[repeat(1,minmax(0,1fr))]", classes);
    }

    [Fact]
    public void Columns_gaps_and_class_map_to_theme_variables()
    {
        var classes = GridClasses.Build(3, GridSpacing.Lg, GridSpacing.Md, " w-full ");

        Assert.Equal(
            "grid grid-cols-[repeat(3,minmax(0,1fr))] gap-y-[var(--spacing-lg)] gap-x-[var(--spacing-md)] w-full",
            classes);
    }

    [Theory]
    [InlineData(GridSpacing.Xs, "gap-y-[var(--spacing-xs)]")]
    [InlineData(GridSpacing.Sm, "gap-y-[var(--spacing-sm)]")]
    [InlineData(GridSpacing.Md, "gap-y-[var(--spacing-md)]")]
    [InlineData(GridSpacing.Xl, "gap-y-[var(--spacing-xl)]")]
    public void Row_spacing_reads_the_matching_theme_step(GridSpacing spacing, string expected)
    {
        var classes = GridClasses.Build(2, spacing, GridSpacing.None, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(GridSpacing.Xs, "gap-x-[var(--spacing-xs)]")]
    [InlineData(GridSpacing.Sm, "gap-x-[var(--spacing-sm)]")]
    [InlineData(GridSpacing.Lg, "gap-x-[var(--spacing-lg)]")]
    [InlineData(GridSpacing.Xl, "gap-x-[var(--spacing-xl)]")]
    public void Column_spacing_reads_the_matching_theme_step(GridSpacing spacing, string expected)
    {
        var classes = GridClasses.Build(2, GridSpacing.None, spacing, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Columns_below_one_throw(int columns)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(columns, GridSpacing.None, GridSpacing.None, null));
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(2, (GridSpacing)99, GridSpacing.None, null));
    }
}
