using ReactorStack.Primitives;
using ReactorStack.Layout.Grid;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class GridTests
{
    [Fact]
    public void Default_is_one_column_without_gaps()
    {
        var classes = GridClasses.Build(null, SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(
            "grid grid-cols-[repeat(1,minmax(0,1fr))] justify-self-stretch self-stretch",
            classes);
    }

    [Fact]
    public void Columns_gaps_and_class_map_to_theme_variables()
    {
        var classes = GridClasses.Build(
            "*,*,*",
            SpacingScale.Lg,
            SpacingScale.Md,
            LayoutOptions.Center,
            LayoutOptions.End,
            " w-full ");

        Assert.Equal(
            "grid grid-cols-[minmax(0,1fr)_minmax(0,1fr)_minmax(0,1fr)] justify-self-center self-end gap-y-[var(--spacing-lg)] gap-x-[var(--spacing-md)] w-full",
            classes);
    }

    [Theory]
    [InlineData(SpacingScale.Xs, "gap-y-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "gap-y-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Md, "gap-y-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Xl, "gap-y-[var(--spacing-xl)]")]
    public void Row_spacing_reads_the_matching_theme_step(SpacingScale spacing, string expected)
    {
        var classes = GridClasses.Build("*,*", spacing, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(SpacingScale.Xs, "gap-x-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "gap-x-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Lg, "gap-x-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "gap-x-[var(--spacing-xl)]")]
    public void Column_spacing_reads_the_matching_theme_step(SpacingScale spacing, string expected)
    {
        var classes = GridClasses.Build("*,*", SpacingScale.None, spacing, LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Fact]
    public void Unknown_spacing_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build("*,*", (SpacingScale)99, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null));
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, "justify-self-start")]
    [InlineData(LayoutAlignment.Center, "justify-self-center")]
    [InlineData(LayoutAlignment.End, "justify-self-end")]
    [InlineData(LayoutAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_grid_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = GridClasses.Build("*,*", SpacingScale.None, SpacingScale.None, new LayoutOptions(alignment, false), LayoutOptions.Fill, null);

        Assert.Contains(expected, classes);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, " self-start")]
    [InlineData(LayoutAlignment.Center, " self-center")]
    [InlineData(LayoutAlignment.End, " self-end")]
    [InlineData(LayoutAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_grid_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var classes = GridClasses.Build("*,*", SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, new LayoutOptions(alignment, false), null);

        Assert.Contains(expected, classes);
        Assert.DoesNotContain("h-full", classes);
    }

    [Fact]
    public void Column_definitions_replace_equal_columns()
    {
        var classes = GridClasses.Build(
            "*, 2*, Auto, 300, 6rem",
            SpacingScale.None,
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null);

        Assert.Equal(
            "grid grid-cols-[minmax(0,1fr)_minmax(0,2fr)_auto_300px_6rem] justify-self-stretch self-stretch",
            classes);
    }

    [Fact]
    public void Row_definitions_and_padding_read_through_to_the_class()
    {
        var classes = GridClasses.Build(
            "*,*",
            SpacingScale.Md,
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            " h-40 ",
            "Auto, *, 4rem",
            SpacingScale.Sm);

        Assert.Equal(
            "grid grid-cols-[minmax(0,1fr)_minmax(0,1fr)] grid-rows-[auto_minmax(0,1fr)_4rem] justify-self-stretch self-stretch gap-y-[var(--spacing-md)] p-[var(--spacing-sm)] h-40",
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
            definition,
            SpacingScale.None,
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null);

        Assert.Contains($"grid-cols-[{expected}]", classes);
        Assert.DoesNotContain("repeat(", classes);
    }

    [Fact]
    public void Space_separated_definitions_match_commas()
    {
        var commas = GridClasses.Build("*,2*,Auto", SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null);
        var spaces = GridClasses.Build("*  2* Auto", SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null);
        var mixed = GridClasses.Build("*,, 2*,,Auto", SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null);

        Assert.Equal(commas, spaces);
        Assert.Equal(commas, mixed);
    }

    [Fact]
    public void Blank_columns_stay_one_star_column()
    {
        var classes = GridClasses.Build(
            "  ",
            SpacingScale.None,
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
            null,
            "  ");

        Assert.Contains("grid-cols-[repeat(1,minmax(0,1fr))]", classes);
        Assert.DoesNotContain("grid-rows-", classes);
    }

    [Theory]
    [InlineData("foo")]
    [InlineData(",")]
    [InlineData("-1")]
    [InlineData("-2*")]
    [InlineData("1.2.3px")]
    [InlineData("10 px")]
    public void Invalid_definitions_throw(string definitions)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GridClasses.Build(definitions, SpacingScale.None, SpacingScale.None, LayoutOptions.Fill, LayoutOptions.Fill, null));
    }

    [Theory]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Md, "p-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_reads_the_matching_theme_step(SpacingScale padding, string expected)
    {
        var classes = GridClasses.Build(
            null,
            SpacingScale.None,
            SpacingScale.None,
            LayoutOptions.Fill,
            LayoutOptions.Fill,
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
                null,
                SpacingScale.None,
                SpacingScale.None,
                LayoutOptions.Fill,
                LayoutOptions.Fill,
                null,
                null,
                (SpacingScale)99));
    }
}
