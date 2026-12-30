using System.Collections;
using ReactorStack.Layout.CollectionView;
using ReactorStack.Layout.ScrollView;
using ReactorStack.Primitives;

namespace ReactorStack.Tests;

public sealed class CollectionViewTests
{
    [Fact]
    public void Default_is_a_vertical_list_that_fills_its_parent()
    {
        var frame = CollectionViewClasses.Frame(LayoutOptions.Fill, LayoutOptions.Fill, null);
        var port = CollectionViewClasses.Port(
            ItemsLayout.VerticalList,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Default,
            SnapPointsType.None);

        Assert.Equal("min-h-0 min-w-0 justify-self-stretch self-stretch", frame);
        Assert.Equal("h-full w-full min-h-0 min-w-0 overflow-y-auto overflow-x-hidden", port);
        Assert.Equal("list", CollectionViewClasses.Role(SelectionMode.None));
        Assert.Equal("listitem", CollectionViewClasses.ItemRole(SelectionMode.None));
        Assert.Null(CollectionViewClasses.ItemsStyle(ItemsLayout.VerticalList, 1, 0, 0, 0));
    }

    [Fact]
    public void Layout_scroll_bars_and_snap_map_to_classes()
    {
        var horizontal = CollectionViewClasses.Port(
            ItemsLayout.HorizontalList,
            ScrollBarVisibility.Always,
            ScrollBarVisibility.Default,
            SnapPointsType.Mandatory);
        var hidden = CollectionViewClasses.Port(
            ItemsLayout.VerticalList,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Never,
            SnapPointsType.None);

        Assert.Contains("overflow-x-scroll", horizontal);
        Assert.Contains("overflow-y-hidden", horizontal);
        Assert.Contains("[scroll-snap-type:x_mandatory]", horizontal);
        Assert.Contains("[scrollbar-width:none]", hidden);
        Assert.Equal("flex w-max flex-row", CollectionViewClasses.Items(ItemsLayout.HorizontalList));
        Assert.Equal("grid", CollectionViewClasses.Items(ItemsLayout.VerticalGrid));
        Assert.Equal("listbox", CollectionViewClasses.Role(SelectionMode.Multiple));
        Assert.Equal("option", CollectionViewClasses.ItemRole(SelectionMode.Single));
    }

    [Fact]
    public void Grid_span_and_spacing_are_inline_styles()
    {
        Assert.Equal("gap: 8px;", CollectionViewClasses.ItemsStyle(ItemsLayout.VerticalList, 1, 8, 0, 0));
        Assert.Equal(
            "grid-template-columns: repeat(2, minmax(0, 1fr)); column-gap: 12px; row-gap: 4px;",
            CollectionViewClasses.ItemsStyle(ItemsLayout.VerticalGrid, 2, 0, 12, 4));
        Assert.Equal(
            "grid-template-rows: repeat(3, auto); grid-auto-flow: column; column-gap: 1px; row-gap: 2px;",
            CollectionViewClasses.ItemsStyle(ItemsLayout.HorizontalGrid, 3, 0, 1, 2));
    }

    [Fact]
    public void Selected_item_and_single_snap_mark_the_row()
    {
        var selected = CollectionViewClasses.Item(true, true, SnapPointsType.MandatorySingle, SnapPointsAlignment.Center);

        Assert.Contains("bg-[hsl(var(--muted))]", selected);
        Assert.Contains("cursor-pointer", selected);
        Assert.Contains("[scroll-snap-align:center]", selected);
        Assert.Contains("[scroll-snap-stop:always]", selected);
        Assert.DoesNotContain("scroll-snap", CollectionViewClasses.Item(false, false, SnapPointsType.None, SnapPointsAlignment.Start));
    }

    [Fact]
    public void Invalid_values_throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(span: 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(itemSpacing: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(itemSpacing: double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(horizontalSpacing: double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(threshold: -2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(layout: (ItemsLayout)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => Check(selection: (SelectionMode)99));
    }

    [Fact]
    public void Flat_source_reads_items_and_a_resizable_list()
    {
        var list = new List<string> { "Red", "Blue" };
        var sheet = CollectionSource.Read<string, object>(list, false);
        string[] fixedItems = ["Red"];

        Assert.Equal(2, sheet.ItemCount);
        Assert.Same(list, sheet.Sections[0].Mutable);
        Assert.False(sheet.Sections[0].HasGroup);
        Assert.Null(CollectionSource.Read<string, object>(fixedItems, false).Sections[0].Mutable);
        Assert.True(CollectionSource.Read<string, object>(null, false).IsEmpty);
        Assert.Equal("Red", CollectionSource.Text("Red"));
        Assert.Equal("", CollectionSource.Text<string>(null!));
    }

    [Fact]
    public void Grouped_source_reads_each_group()
    {
        var dawn = new Pack("Red", "Gold");
        var tide = new Pack("Blue");
        var sheet = CollectionSource.Read<string, Pack>(new List<Pack> { dawn, tide }, true);

        Assert.Equal(3, sheet.ItemCount);
        Assert.Equal(["Red", "Gold"], sheet.Sections[0].Items);
        Assert.Same(dawn, sheet.Sections[0].Mutable);
        Assert.Equal("Blue", sheet.ItemAt(2));
        Assert.Throws<ArgumentException>(() => CollectionSource.Read<string, Plain>(new Plain[] { new Plain() }, true));
        Assert.Throws<ArgumentException>(() => CollectionSource.Read<string, object>(new ArrayList { "Red", 1 }, false));
    }

    [Fact]
    public void Drag_puts_the_item_at_the_dropped_index()
    {
        var list = new List<string> { "a", "b", "c", "d" };

        Assert.True(CollectionOrder.Move(list, 0, 2));
        Assert.Equal(["b", "c", "a", "d"], list);
        Assert.False(CollectionOrder.Move(list, 1, 1));

        var dawn = new List<string> { "a", "b" };
        var tide = new List<string> { "c", "d" };
        Assert.True(CollectionOrder.MoveAcross(dawn, 0, tide, 1));
        Assert.Equal(["b"], dawn);
        Assert.Equal(["c", "a", "d"], tide);
    }

    [Fact]
    public void Selection_toggles_and_the_threshold_arms_once()
    {
        var added = CollectionSelection.Toggle<string>(["Red"], "Blue");
        var removed = CollectionSelection.Toggle(added, "Red");

        Assert.Equal(["Red", "Blue"], added);
        Assert.Equal(["Blue"], removed);
        Assert.True(CollectionSelection.IsSelected(SelectionMode.Single, "Red", null, "Red"));
        Assert.False(CollectionSelection.IsSelected<string>(SelectionMode.Single, null, null, "Red"));
        Assert.False(CollectionSelection.IsSelected(SelectionMode.None, "Red", null, "Red"));
        Assert.Empty(CollectionSelection.Previous<string>(null));
        Assert.Equal(["Red"], CollectionSelection.Chosen("Red"));
        Assert.Equal(3, CollectionSelection.Move(0, 4, "End"));
        Assert.Equal(0, CollectionSelection.Move(2, 4, "Home"));
        Assert.Equal(1, CollectionSelection.Move(0, 4, "ArrowDown"));
        Assert.Equal(2, CollectionSelection.Move(2, 4, "a"));
        Assert.False(CollectionSelection.Raise(0, -1, true));
        Assert.True(CollectionSelection.Raise(2, 2, true));
        Assert.False(CollectionSelection.Raise(2, 2, false));
        Assert.False(CollectionSelection.Raise(3, 2, true));
    }

    [Fact]
    public void Scroll_mode_keeps_the_offset_the_visible_items_or_the_end()
    {
        var offset = CollectionViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepScrollOffset, true, true, 40, 0, 100, 180, 50);
        var shifted = CollectionViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepItemsInView, true, true, 40, 0, 100, 180, 50);
        var appended = CollectionViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepItemsInView, true, false, 40, 0, 100, 180, 50);
        var end = CollectionViewClasses.ScrollOffset(ItemsUpdatingScrollMode.KeepLastItemInView, true, false, 40, 3, 100, 180, 50);

        Assert.Equal((40d, 0d), offset);
        Assert.Equal((120d, 0d), shifted);
        Assert.Equal((40d, 0d), appended);
        Assert.Equal((130d, 3d), end);
    }

    private static void Check(
        ItemsLayout layout = ItemsLayout.VerticalList,
        int span = 1,
        double itemSpacing = 0,
        double horizontalSpacing = 0,
        double verticalSpacing = 0,
        int threshold = -1,
        SelectionMode selection = SelectionMode.None) =>
        CollectionViewClasses.Check(
            layout,
            span,
            itemSpacing,
            horizontalSpacing,
            verticalSpacing,
            SnapPointsType.None,
            SnapPointsAlignment.Start,
            ScrollBarVisibility.Default,
            ScrollBarVisibility.Default,
            threshold,
            ItemsUpdatingScrollMode.KeepScrollOffset,
            selection);

    private sealed class Pack : List<string>
    {
        public Pack(params string[] names)
            : base(names)
        {
        }
    }

    private sealed class Plain
    {
    }
}
