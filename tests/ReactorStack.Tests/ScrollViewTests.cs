using ReactorStack.Primitives;
using ReactorStack.Layout.ScrollView;
using ReactorStack.Theme;

namespace ReactorStack.Tests;

public sealed class ScrollViewTests
{
    [Fact]
    public void Default_scrolls_vertically_and_fills_its_parent()
    {
        var frame = ScrollClasses.Frame(LayoutOptions.Fill, LayoutOptions.Fill, SpacingScale.None, null);

        Assert.Equal("min-h-0 min-w-0 justify-self-stretch self-stretch", frame);
        Assert.Equal(
            "grid h-full w-full min-h-0 min-w-0 overflow-x-hidden overflow-y-auto grid-cols-1 grid-rows-[minmax(100%,max-content)]",
            ScrollClasses.Port(ScrollOrientation.Vertical, ScrollBarVisibility.Default, ScrollBarVisibility.Default));
    }

    [Fact]
    public void Alignment_padding_and_class_map_to_theme_variables()
    {
        var frame = ScrollClasses.Frame(LayoutOptions.Center, LayoutOptions.End, SpacingScale.Sm, " w-full ");

        Assert.Equal("min-h-0 min-w-0 justify-self-center self-end p-[var(--spacing-sm)] w-full", frame);
    }

    [Theory]
    [InlineData(ScrollOrientation.Horizontal, "grid h-full w-full min-h-0 min-w-0 overflow-x-auto overflow-y-hidden grid-cols-[minmax(100%,max-content)] grid-rows-1")]
    [InlineData(ScrollOrientation.Both, "grid h-full w-full min-h-0 min-w-0 overflow-x-auto overflow-y-auto grid-cols-[minmax(100%,max-content)] grid-rows-[minmax(100%,max-content)]")]
    [InlineData(ScrollOrientation.Neither, "grid h-full w-full min-h-0 min-w-0 overflow-x-hidden overflow-y-hidden grid-cols-1 grid-rows-1")]
    public void Orientation_chooses_the_scroll_axis(ScrollOrientation orientation, string expected) =>
        Assert.Equal(expected, ScrollClasses.Port(orientation, ScrollBarVisibility.Default, ScrollBarVisibility.Default));

    [Theory]
    [InlineData(SpacingScale.Xs, "p-[var(--spacing-xs)]")]
    [InlineData(SpacingScale.Sm, "p-[var(--spacing-sm)]")]
    [InlineData(SpacingScale.Md, "p-[var(--spacing-md)]")]
    [InlineData(SpacingScale.Lg, "p-[var(--spacing-lg)]")]
    [InlineData(SpacingScale.Xl, "p-[var(--spacing-xl)]")]
    public void Padding_reads_the_matching_theme_step(SpacingScale spacing, string expected)
    {
        var frame = ScrollClasses.Frame(LayoutOptions.Fill, LayoutOptions.Fill, spacing, null);

        Assert.Contains(expected, frame);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, "justify-self-start")]
    [InlineData(LayoutAlignment.Center, "justify-self-center")]
    [InlineData(LayoutAlignment.End, "justify-self-end")]
    [InlineData(LayoutAlignment.Fill, "justify-self-stretch")]
    public void Horizontal_alignment_places_the_scroll_view_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var frame = ScrollClasses.Frame(new LayoutOptions(alignment, false), LayoutOptions.Fill, SpacingScale.None, null);

        Assert.Contains(expected, frame);
        Assert.DoesNotContain("items-", frame);
    }

    [Theory]
    [InlineData(LayoutAlignment.Start, " self-start")]
    [InlineData(LayoutAlignment.Center, " self-center")]
    [InlineData(LayoutAlignment.End, " self-end")]
    [InlineData(LayoutAlignment.Fill, " self-stretch")]
    public void Vertical_alignment_places_the_scroll_view_in_its_parent(LayoutAlignment alignment, string expected)
    {
        var frame = ScrollClasses.Frame(LayoutOptions.Fill, new LayoutOptions(alignment, false), SpacingScale.None, null);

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
    public void Unknown_padding_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ScrollClasses.Frame(LayoutOptions.Fill, LayoutOptions.Fill, (SpacingScale)99, null));
    }
}
