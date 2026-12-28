using ReactorStack.Layout.Grid;

namespace ReactorStack.Tests;

public sealed class GridTests
{
    [Fact]
    public void Default_is_one_column_without_gaps()
    {
        var classes = GridClasses.Build(1, GridSpacing.None, GridSpacing.None, GridAlignment.Fill, GridAlignment.Fill, null);

        Assert.Equal(
            "grid grid-cols-[repeat(1,minmax(0,1fr))] justify-self-stretch self-stretch",
            classes);
    }

    [Fact]
    public void Columns_gaps_and_class_map_to_theme_variables()
    {
        var classes = GridClasses.Build(
            3,
            GridSpacing.Lg,
            GridSpacing.Md,
            GridAlignment.Center,
            GridAlignment.End,
            " w-full ");

        Assert.Equal(
            "grid grid-cols-[repeat(3,minmax(0,1fr))] justify-self-center self-end gap-y-[var(--spacing-lg)] gap-x-[var(--spacing-md)] w-full",
            classes);
    }

    [Theory]
    [InlineData(GridSpacing.Xs, "gap-y-[var(--spacing-xs)]")]
    [InlineData(GridSpacing.Sm, "gap-y-[var(--spacing-sm)]")]
    [InlineData(GridSpacing.Md, "gap-y-[var(--spacing-md)]")]
    [InlineData(GridSpacing.Xl, "gap-y-[var(--spacing-xl)]")]
    public void Row_spacing_reads_the_matching_theme_step(GridSpacing spacing, string expected)
    {
        var classes = GridClasses.Build(2, spacing, GridSpacing.None, GridAlignment.Fill, GridAlignment.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(GridSpacing.Xs, "gap-x-[var(--spacing-xs)]")]
    [InlineData(GridSpacing.Sm, "gap-x-[var(--spacing-sm)]")]
    [InlineData(GridSpacing.Lg, "gap-x-[var(--spacing-lg)]")]
    [InlineData(GridSpacing.Xl, "gap-x-[var(--spacing-xl)]")]
    public void Column_spacing_reads_the_matching_theme_step(GridSpacing spacing, string expected)
    {
        var classes = GridClasses.Build(2, GridSpacing.None, spacing, GridAlignment.Fill, GridAlignment.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Columns_below_one_throw(int columns)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(columns, GridSpacing.None, GridSpacing.None, GridAlignment.Fill, GridAlignment.Fill, null));
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(2, (GridSpacing)99, GridSpacing.None, GridAlignment.Fill, GridAlignment.Fill, null));
    }

    [Theory]
    [InlineData(GridAlignment.Start, "justify-self-start")]
    [InlineData(GridAlignment.Center, "justify-self-center")]
    [InlineData(GridAlignment.End, "justify-self-end")]
    [InlineData(GridAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_grid_in_its_parent(GridAlignment alignment, string expected)
    {
        var classes = GridClasses.Build(2, GridSpacing.None, GridSpacing.None, alignment, GridAlignment.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(GridAlignment.Start, " self-start")]
    [InlineData(GridAlignment.Center, " self-center")]
    [InlineData(GridAlignment.End, " self-end")]
    [InlineData(GridAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_grid_in_its_parent(GridAlignment alignment, string expected)
    {
        var classes = GridClasses.Build(2, GridSpacing.None, GridSpacing.None, GridAlignment.Fill, alignment, null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("h-full", classes);
    }

    [Fact]
    public void Unknown_alignment_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(2, GridSpacing.None, GridSpacing.None, (GridAlignment)99, GridAlignment.Fill, null));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(2, GridSpacing.None, GridSpacing.None, GridAlignment.Fill, (GridAlignment)99, null));
    }

    [Fact]
    public void Flowing_cell_has_no_placement() => Assert.Null(GridClasses.CellStyle(null, null, 1, 1));

    [Fact]
    public void Spans_and_indexes_map_to_css_grid_lines()
    {
        Assert.Equal("grid-column: span 2;", GridClasses.CellStyle(null, null, 2, 1));
        Assert.Equal("grid-row: span 3;", GridClasses.CellStyle(null, null, 1, 3));
        Assert.Equal("grid-column: 1 / span 2;", GridClasses.CellStyle(0, null, 2, 1));
        Assert.Equal("grid-row: 2;", GridClasses.CellStyle(null, 1, 1, 1));
        Assert.Equal(
            "grid-column: 3 / span 2; grid-row: 1 / span 2;",
            GridClasses.CellStyle(2, 0, 2, 2));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    public void Invalid_cell_placement_throws(int column, int columnSpan)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.CellStyle(column, null, columnSpan, 1));
    }

    [Fact]
    public void Column_definitions_replace_equal_columns()
    {
        var classes = GridClasses.Build(
            1,
            GridSpacing.None,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            null,
            "*, 2*, Auto, 300, 6rem");

        Assert.Equal(
            "grid grid-cols-[minmax(0,1fr)_minmax(0,2fr)_auto_300px_6rem] justify-self-stretch self-stretch",
            classes);
    }

    [Fact]
    public void Row_definitions_and_padding_read_through_to_the_class()
    {
        var classes = GridClasses.Build(
            2,
            GridSpacing.Md,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            " h-40 ",
            null,
            "Auto, *, 4rem",
            GridSpacing.Sm);

        Assert.Equal(
            "grid grid-cols-[repeat(2,minmax(0,1fr))] grid-rows-[auto_minmax(0,1fr)_4rem] justify-self-stretch self-stretch gap-y-[var(--spacing-md)] p-[var(--spacing-sm)] h-40",
            classes);
    }

    [Theory]
    [InlineData("*", "minmax(0,1fr)")]
    [InlineData("1*", "minmax(0,1fr)")]
    [InlineData("2.5*", "minmax(0,2.5fr)")]
    [InlineData("auto", "auto")]
    [InlineData("AUTO", "auto")]
    [InlineData("0", "0px")]
    [InlineData("12.5", "12.5px")]
    [InlineData("var(--spacing-md)", "var(--spacing-md)")]
    public void Definition_tokens_map_to_css_tracks(string definition, string expected)
    {
        var classes = GridClasses.Build(
            9,
            GridSpacing.None,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            null,
            definition);

        Assert.Contains($"grid-cols-[{expected}]", classes);
        Assert.DoesNotContain("repeat(", classes);
    }

    [Fact]
    public void Blank_definitions_keep_the_column_count()
    {
        var classes = GridClasses.Build(
            3,
            GridSpacing.None,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            null,
            "  ",
            "  ");

        Assert.Contains("grid-cols-[repeat(3,minmax(0,1fr))]", classes);
        Assert.DoesNotContain("grid-rows-", classes);
    }

    [Fact]
    public void Definitions_do_not_require_a_column_count()
    {
        var classes = GridClasses.Build(
            0,
            GridSpacing.None,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            null,
            "*");

        Assert.Contains("grid-cols-[minmax(0,1fr)]", classes);
    }

    [Theory]
    [InlineData("foo")]
    [InlineData("*,,auto")]
    [InlineData("-1")]
    [InlineData("-2*")]
    [InlineData("1.2.3px")]
    [InlineData("10 px")]
    public void Invalid_definitions_throw(string definitions)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(1, GridSpacing.None, GridSpacing.None, GridAlignment.Fill, GridAlignment.Fill, null, definitions));
    }

    [Theory]
    [InlineData(GridSpacing.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(GridSpacing.Md, "p-[var(--spacing-md)]")]
    [InlineData(GridSpacing.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_reads_the_matching_theme_step(GridSpacing padding, string expected)
    {
        var classes = GridClasses.Build(
            1,
            GridSpacing.None,
            GridSpacing.None,
            GridAlignment.Fill,
            GridAlignment.Fill,
            null,
            null,
            null,
            padding);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Unknown_padding_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(
                1,
                GridSpacing.None,
                GridSpacing.None,
                GridAlignment.Fill,
                GridAlignment.Fill,
                null,
                null,
                null,
                (GridSpacing)99));
    }
}
