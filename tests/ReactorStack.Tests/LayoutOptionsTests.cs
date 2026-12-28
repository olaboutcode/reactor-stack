using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class LayoutOptionsTests
{
    [Fact]
    public void Fill_is_the_default_field_and_does_not_expand()
    {
        Assert.Equal(LayoutAlignment.Fill, LayoutOptions.Fill.Alignment);
        Assert.False(LayoutOptions.Fill.Expands);
        Assert.Equal(LayoutOptions.Fill, new LayoutOptions(LayoutAlignment.Fill, false));
    }

    [Fact]
    public void Start_center_and_end_do_not_expand()
    {
        Assert.Equal(new LayoutOptions(LayoutAlignment.Start, false), LayoutOptions.Start);
        Assert.Equal(new LayoutOptions(LayoutAlignment.Center, false), LayoutOptions.Center);
        Assert.Equal(new LayoutOptions(LayoutAlignment.End, false), LayoutOptions.End);
    }

    [Fact]
    public void Constructor_keeps_alignment_and_expansion()
    {
        var options = new LayoutOptions(LayoutAlignment.End, true);

        Assert.Equal(LayoutAlignment.End, options.Alignment);
        Assert.True(options.Expands);
    }

    [Fact]
    public void Default_value_is_start_and_does_not_expand()
    {
        var options = default(LayoutOptions);

        Assert.Equal(LayoutAlignment.Start, options.Alignment);
        Assert.False(options.Expands);
    }

    [Fact]
    public void Invalid_alignment_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LayoutOptions((LayoutAlignment)99, false));
        var options = LayoutOptions.Fill;
        Assert.Throws<ArgumentOutOfRangeException>(() => options.Alignment = (LayoutAlignment)99);
    }
}
