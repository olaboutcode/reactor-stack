using ReactorStack.Layout.ScrollView;

namespace ReactorStack.Tests;

public sealed class ScrollViewTests
{
    [Fact]
    public void Default_scrolls_vertically_and_fills_its_parent()
    {
        var frame = ScrollClasses.Frame(ScrollAlignment.Fill, ScrollAlignment.Fill, ScrollSpacing.None, null);

        Assert.Equal("min-h-0 min-w-0 justify-self-stretch self-stretch", frame);
        Assert.Equal(
            "grid h-full w-full min-h-0 min-w-0 overflow-x-hidden overflow-y-auto grid-cols-1 grid-rows-[minmax(100%,max-content)]",
            ScrollClasses.Port(ScrollOrientation.Vertical, ScrollBarVisibility.Default, ScrollBarVisibility.Default));
    }

    [Fact]
    public void Alignment_padding_and_class_map_to_theme_variables()
    {
        var frame = ScrollClasses.Frame(ScrollAlignment.Center, ScrollAlignment.End, ScrollSpacing.Sm, " w-full ");

        Assert.Equal("min-h-0 min-w-0 justify-self-center self-end p-[var(--spacing-sm)] w-full", frame);
    }

    [Theory]
    [InlineData(ScrollOrientation.Horizontal, "grid h-full w-full min-h-0 min-w-0 overflow-x-auto overflow-y-hidden grid-cols-[minmax(100%,max-content)] grid-rows-1")]
    [InlineData(ScrollOrientation.Both, "grid h-full w-full min-h-0 min-w-0 overflow-x-auto overflow-y-auto grid-cols-[minmax(100%,max-content)] grid-rows-[minmax(100%,max-content)]")]
    [InlineData(ScrollOrientation.Neither, "grid h-full w-full min-h-0 min-w-0 overflow-x-hidden overflow-y-hidden grid-cols-1 grid-rows-1")]
    public void Orientation_chooses_the_scroll_axis(ScrollOrientation orientation, string expected) =>
        Assert.Equal(expected, ScrollClasses.Port(orientation, ScrollBarVisibility.Default, ScrollBarVisibility.Default));

    [Theory]
    [InlineData(ScrollSpacing.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(ScrollSpacing.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(ScrollSpacing.Md, "p-[var(--spacing-md)]")]
    [InlineData(ScrollSpacing.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(ScrollSpacing.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_reads_the_matching_theme_step(ScrollSpacing spacing, string expected)
    {
        var frame = ScrollClasses.Frame(ScrollAlignment.Fill, ScrollAlignment.Fill, spacing, null);

        Assert.Contains(expected, frame);
    }

    [Theory]
    [InlineData(ScrollAlignment.Start, "justify-self-start")]
    [InlineData(ScrollAlignment.Center, "justify-self-center")]
    [InlineData(ScrollAlignment.End, "justify-self-end")]
    [InlineData(ScrollAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_scroll_view_in_its_parent(ScrollAlignment alignment, string expected)
    {
        var frame = ScrollClasses.Frame(alignment, ScrollAlignment.Fill, ScrollSpacing.None, null);

        Assert.Contains(expected, frame);
        Assert.DoesNotContain("items-", frame);
    }

    [Theory]
    [InlineData(ScrollAlignment.Start, " self-start")]
    [InlineData(ScrollAlignment.Center, " self-center")]
    [InlineData(ScrollAlignment.End, " self-end")]
    [InlineData(ScrollAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_scroll_view_in_its_parent(ScrollAlignment alignment, string expected)
    {
        var frame = ScrollClasses.Frame(ScrollAlignment.Fill, alignment, ScrollSpacing.None, null);

        Assert.Contains(expected, frame);
        Assert.DoesNotContain("h-full", frame);
    }

    [Fact]
    public void Always_reserves_the_bar_and_never_hides_it()
    {
        var always = ScrollClasses.Port(ScrollOrientation.Vertical, ScrollBarVisibility.Default, ScrollBarVisibility.Always);
        var never = ScrollClasses.Port(ScrollOrientation.Vertical, ScrollBarVisibility.Default, ScrollBarVisibility.Never);

        Assert.Contains("overflow-y-scroll", always);
        Assert.DoesNotContain("scrollbar-width", always);
        Assert.Contains("overflow-y-auto", never);
        Assert.Contains("[scrollbar-width:none]", never);
    }

    [Fact]
    public void Mixed_bar_visibility_keeps_a_bar_that_should_show()
    {
        var classes = ScrollClasses.Port(ScrollOrientation.Both, ScrollBarVisibility.Default, ScrollBarVisibility.Never);

        Assert.Contains("overflow-x-auto", classes);
        Assert.Contains("overflow-y-auto", classes);
        Assert.DoesNotContain("scrollbar-width", classes);
    }

    [Theory]
    [InlineData(ScrollOrientation.Vertical, ScrollToPosition.End, "end", "nearest")]
    [InlineData(ScrollOrientation.Horizontal, ScrollToPosition.Start, "nearest", "start")]
    [InlineData(ScrollOrientation.Both, ScrollToPosition.Center, "center", "center")]
    [InlineData(ScrollOrientation.Neither, ScrollToPosition.MakeVisible, "nearest", "nearest")]
    public void Scroll_to_position_maps_to_the_scrolling_axis(
        ScrollOrientation orientation,
        ScrollToPosition position,
        string block,
        string inline)
    {
        Assert.Equal(block, ScrollClasses.Block(orientation, position));
        Assert.Equal(inline, ScrollClasses.Inline(orientation, position));
    }

    [Fact]
    public void Unknown_orientation_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Port((ScrollOrientation)99, ScrollBarVisibility.Default, ScrollBarVisibility.Default));
    }

    [Fact]
    public void Unknown_bar_visibility_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Port(ScrollOrientation.Vertical, ScrollBarVisibility.Default, (ScrollBarVisibility)99));
    }

    [Fact]
    public void Unknown_scroll_position_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Block(ScrollOrientation.Vertical, (ScrollToPosition)99));
    }

    [Fact]
    public void Unknown_alignment_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Frame((ScrollAlignment)99, ScrollAlignment.Fill, ScrollSpacing.None, null));
    }

    [Fact]
    public void Unknown_padding_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Frame(ScrollAlignment.Fill, ScrollAlignment.Fill, (ScrollSpacing)99, null));
    }
}
