using System.Collections;
using ReactorStack.Layout.CarouselView;
using ReactorStack.Layout.CollectionView;
using ReactorStack.Layout.ScrollView;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class CarouselViewTests
{
    [Fact]
    public void Default_is_a_horizontal_page_that_fills_its_parent()
    {
        var frame = CarouselViewClasses.Frame(LayoutOptions.Fill, LayoutOptions.Fill, null);
        var port = CarouselViewClasses.Port(
            ItemsLayout.HorizontalList,
            true,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Default,
            SnapPointsType.MandatorySingle);

        Assert.Equal("min-h-0 min-w-0 overflow-hidden justify-self-stretch self-stretch", frame);
        Assert.Equal("h-full w-full min-h-0 min-w-0 items-start flex flex-row overflow-x-auto overflow-y-hidden [scroll-snap-type:x_mandatory]", port);
        Assert.Equal("center", CarouselViewClasses.AlignName(SnapPointsAlignment.Center));
        Assert.Contains("[scroll-snap-align:center]", CarouselViewClasses.Item(SnapPointsType.MandatorySingle, SnapPointsAlignment.Center));
        Assert.Contains("[scroll-snap-stop:always]", CarouselViewClasses.Item(SnapPointsType.MandatorySingle, SnapPointsAlignment.Center));
        Assert.Equal("flex: 0 0 100%; height: 100%;", CarouselViewClasses.ItemStyle(ItemsLayout.HorizontalList, 0, 0, 0, 0));
    }

    [Fact]
    public void Vertical_list_scrolls_on_y_and_a_closed_swipe_does_not()
    {
        var vertical = CarouselViewClasses.Port(
            ItemsLayout.VerticalList,
            true,
            ScrollBarVisibility.Always,
            ScrollBarVisibility.Never,
            SnapPointsType.Mandatory);
        var still = CarouselViewClasses.Port(
            ItemsLayout.HorizontalList,
            false,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Default,
            SnapPointsType.MandatorySingle);

        Assert.Contains("flex-col", vertical);
        Assert.Contains("overflow-y-auto", vertical);
        Assert.Contains("overflow-x-hidden", vertical);
        Assert.Contains("[scrollbar-width:none]", vertical);
        Assert.Contains("[scroll-snap-type:y_mandatory]", vertical);
        Assert.Equal("h-full w-full min-h-0 min-w-0 items-start flex flex-row overflow-hidden", still);
        Assert.DoesNotContain("scroll-snap", CarouselViewClasses.Item(SnapPointsType.None, SnapPointsAlignment.Start));
    }

    [Fact]
    public void Peek_insets_the_cross_axis_or_the_four_sides()
    {
        Assert.Equal((0d, 12d, 0d, 12d), PeekInsets.Parse("12", true));
        Assert.Equal((12d, 0d, 12d, 0d), PeekInsets.Parse("12", false));
        Assert.Equal((24d, 0d, 8d, 4d), PeekInsets.Parse("24 0 8 4", true));
        Assert.Equal((0d, 0d, 0d, 0d), PeekInsets.Parse(null, true));
        Assert.Equal("flex: 0 0 calc(100% - 24px - 8px); height: calc(100% - 0px - 4px);", CarouselViewClasses.ItemStyle(ItemsLayout.HorizontalList, 24, 0, 8, 4));
        Assert.Equal("flex: 0 0 calc(100% - 24px - 8px); height: 100%;", CarouselViewClasses.ItemStyle(ItemsLayout.HorizontalList, 24, 0, 8, 0));
        Assert.Equal("flex: 0 0 100%; height: calc(100% - 12px - 12px); margin-top: 12px;", CarouselViewClasses.ItemStyle(ItemsLayout.HorizontalList, 0, 12, 0, 12));
        Assert.Contains("overscroll-behavior: none", CarouselViewClasses.PortStyle(false, false, 0, 0, 0, 0));
        Assert.Contains("scroll-behavior: smooth", CarouselViewClasses.PortStyle(true, true, 1, 2, 3, 4));
        Assert.Contains("scroll-padding: 2px 3px 4px 1px;", CarouselViewClasses.PortStyle(true, true, 1, 2, 3, 4));
    }

    [Fact]
    public void Invalid_values_throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(layout: ItemsLayout.VerticalGrid));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(layout: (ItemsLayout)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(peek: "-1"));
        Assert.Throws<ArgumentException>(() => Check(peek: "1 2"));
        Assert.Throws<ArgumentException>(() => Check(peek: "wide"));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(threshold: -2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(snap: (SnapPointsType)99));
    }

    [Fact]
    public void Position_and_current_item_name_the_same_page()
    {
        var items = CarouselSource.Read<string>(new List<string> { "Red", "Blue" });

        Assert.Equal(["Red", "Blue"], items);
        Assert.Equal(1, CarouselSource.Index(items, 1, "Blue"));
        Assert.Equal(0, CarouselSource.Index(items, 0, null));
        Assert.Equal(0, CarouselSource.Index(CarouselSource.Read<string>(null), 0, null));
        Assert.Equal("", CarouselSource.Text<string>(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => CarouselSource.Index(items, 2, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => CarouselSource.Index(items, -1, null));
        Assert.Throws<ArgumentException>(() => CarouselSource.Index(items, 0, "Blue"));
        Assert.Throws<ArgumentOutOfRangeException>(() => CarouselSource.Index(CarouselSource.Read<string>(null), 1, null));
        Assert.Throws<ArgumentException>(() => CarouselSource.Index(CarouselSource.Read<string>(Array.Empty<string>()), 0, "Red"));
        Assert.Throws<ArgumentException>(() => CarouselSource.Read<string>(new ArrayList { "Red", 1 }));
    }

    [Fact]
    public void Loop_repeats_the_end_pages()
    {
        var items = CarouselSource.Read<string>(new List<string> { "Red", "Blue", "Gold" });
        var looped = CarouselSource.Slots(items, true);
        var open = CarouselSource.Slots(items, false);

        Assert.Equal(5, looped.Count);
        Assert.True(looped[0].Clone);
        Assert.Equal("Gold", looped[0].Item);
        Assert.Equal("Red", looped[1].Item);
        Assert.False(looped[1].Clone);
        Assert.True(looped[^1].Clone);
        Assert.Equal("Red", looped[^1].Item);
        Assert.Equal(3, open.Count);
        Assert.Empty(CarouselSource.Slots(CarouselSource.Read<string>(Array.Empty<string>()), true));
        Assert.Single(CarouselSource.Slots(CarouselSource.Read<string>(new List<string> { "Red" }), true));
    }

    [Fact]
    public void Scroll_mode_keeps_the_offset_the_visible_page_or_the_end()
    {
        var offset = CarouselViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepScrollOffset, false, true, 0, 40, 100, 180, 50);
        var shifted = CarouselViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepItemsInView, false, true, 0, 40, 100, 180, 50);
        var appended = CarouselViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepItemsInView, false, false, 0, 40, 100, 180, 50);
        var end = CarouselViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepLastItemInView, false, false, 3, 40, 100, 180, 50);

        Assert.Equal((0d, 40d), offset);
        Assert.Equal((0d, 120d), shifted);
        Assert.Equal((0d, 40d), appended);
        Assert.Equal((3d, 130d), end);
    }

    private static void Check(
        ItemsLayout layout = ItemsLayout.HorizontalList,
        string? peek = null,
        SnapPointsType snap = SnapPointsType.MandatorySingle,
        int threshold = -1) =>
        CarouselViewClasses.Check(
            layout,
            peek,
            snap,
            SnapPointsAlignment.Center,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Default,
            threshold,
            ItemsUpdatingScrollMode.KeepScrollOffset);
}
