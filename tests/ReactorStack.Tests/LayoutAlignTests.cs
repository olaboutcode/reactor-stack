using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class LayoutAlignTests
{
    [Fact]
    public void No_flag_fills_both_axes()
    {
        Assert.Equal(LayoutOptions.Fill, LayoutAlign.Horizontal(false, false, false, false, false));
        Assert.Equal(LayoutOptions.Fill, LayoutAlign.Vertical(false, false, false, false, false));
    }

    [Fact]
    public void Center_sets_both_axes()
    {
        Assert.Equal(LayoutOptions.Center, LayoutAlign.Horizontal(true, false, false, false, false));
        Assert.Equal(LayoutOptions.Center, LayoutAlign.Vertical(true, false, false, false, false));
    }

    [Fact]
    public void Axis_flag_replaces_center_on_that_axis()
    {
        Assert.Equal(LayoutOptions.Start, LayoutAlign.Horizontal(true, true, false, false, false));
        Assert.Equal(LayoutOptions.Center, LayoutAlign.Vertical(true, false, false, false, false));
        Assert.Equal(LayoutOptions.End, LayoutAlign.Vertical(true, false, false, true, false));
    }

    [Theory]
    [InlineData(true, false, false, false, LayoutAlignment.Start)]
    [InlineData(false, true, false, false, LayoutAlignment.Center)]
    [InlineData(false, false, true, false, LayoutAlignment.End)]
    [InlineData(false, false, false, true, LayoutAlignment.Fill)]
    public void One_horizontal_flag_maps_to_that_alignment(bool start, bool center, bool end, bool fill, LayoutAlignment expected)
    {
        var options = LayoutAlign.Horizontal(false, start, center, end, fill);

        Assert.Equal(expected, options.Alignment);
    }

    [Fact]
    public void Two_flags_on_one_axis_throw()
    {
        Assert.Throws<ArgumentException>(() => LayoutAlign.Horizontal(false, true, true, false, false));
        Assert.Throws<ArgumentException>(() => LayoutAlign.Vertical(false, false, true, true, false));
    }
}
