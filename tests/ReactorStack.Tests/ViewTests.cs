using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class ViewTests
{
    [Fact]
    public void Flowing_view_has_no_placement() => Assert.Null(Frame.Placement(null, null, 1, 1));

    [Fact]
    public void Spans_and_indexes_map_to_css_grid_lines()
    {
        Assert.Equal("grid-column: span 2;", Frame.Placement(null, null, 2, 1));
        Assert.Equal("grid-row: span 3;", Frame.Placement(null, null, 1, 3));
        Assert.Equal("grid-column: 1 / span 2;", Frame.Placement(0, null, 2, 1));
        Assert.Equal("grid-row: 2;", Frame.Placement(null, 1, 1, 1));
        Assert.Equal(
            "grid-column: 3 / span 2; grid-row: 1 / span 2;",
            Frame.Placement(2, 0, 2, 2));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    public void Invalid_cell_placement_throws(int column, int columnSpan)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Frame.Placement(column, null, columnSpan, 1));
    }

    [Fact]
    public void Requested_size_is_an_inline_style()
    {
        Assert.Null(Frame.Size(null, "  "));
        Assert.Equal("width: 4rem;", Frame.Size(" 4rem ", null));
        Assert.Equal("width: 4rem; height: 2rem;", Frame.Size("4rem", "2rem"));
    }
}
