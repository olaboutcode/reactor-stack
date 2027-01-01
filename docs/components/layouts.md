# Layouts

Layouts inherit `Layout`. They take `Padding` and `IsClippedToBounds`, plus the [View](../primitives.md) parameters. `IsEnabled` false marks a layout inert.

`Spacing`, `RowSpacing`, and `ColumnSpacing` are a `SpacingScale` step: `None`, `Xs`, `Sm`, `Md`, `Lg`, or `Xl`. `Padding` and `Margin` are a `Thickness` of those steps. One step sets every side. Two steps are the horizontal sides, then the vertical sides. Four steps are left, top, right, and bottom.

## VStack

`ReactorStack.Layout.VStack`. Stacks its children from the top and honors their horizontal alignment.

`Spacing` is a `SpacingScale` step. `None` adds no gap. The other steps read `--spacing-xs` through `--spacing-xl`.

```razor
<VStack Spacing="SpacingScale.Md" Padding="SpacingScale.Lg">
    <BoxView HStart CornerRadius="RadiusScale.Md" Width="4rem" Height="2.5rem" />
    <BoxView HCenter Color="BoxColor.Muted" CornerRadius="RadiusScale.Md" Width="4rem" Height="2.5rem" />
</VStack>
```

Sample: `/stack`.

## HStack

`ReactorStack.Layout.HStack`. Stacks its children from the start and honors their vertical alignment.

`Spacing` uses the same steps as `VStack` and `Padding`.

```razor
<HStack Spacing="SpacingScale.Sm">
    <BoxView VStart Width="3rem" Height="2rem" />
    <BoxView VEnd Color="BoxColor.Muted" Width="3rem" Height="4rem" />
</HStack>
```

Sample: `/stack`.

## Grid

`ReactorStack.Layout.Grid`. Places children in column order and honors both alignment axes inside the cell.

`Columns` and `Rows` are tracks separated by a comma or a space. `*` and `2*` are star tracks and take leftover space. `Auto` sizes to the content. A number is pixels. A CSS length such as `6rem` is also a track. Leave `Columns` unset for one star column. Leave `Rows` unset and the rows stay implicit, so children keep flowing.

`RowSpacing` and `ColumnSpacing` are a `SpacingScale` step.

A child sets `GridColumn`, `GridRow`, `GridColumnSpan`, and `GridRowSpan` on itself. Indexes are zero-based. A negative index is rejected. A span below 1 is rejected.

```razor
<Grid Columns="* * *" RowSpacing="SpacingScale.Md" ColumnSpacing="SpacingScale.Md">
    <BoxView GridColumnSpan="2" Height="2.5rem">One</BoxView>
    <BoxView Height="2.5rem">Two</BoxView>
    <BoxView GridColumn="0" GridRow="1" GridColumnSpan="3" Height="2.5rem">Three</BoxView>
</Grid>
```

Sample: `/grid`.

## ScrollView

`ReactorStack.Layout.ScrollView`. Scrolls one child.

`Orientation` is `Vertical` by default, or `Horizontal`, `Both`, or `Neither`. A vertical scroll lets the child grow taller than the viewport. A horizontal scroll lets it grow wider. `Neither` clips and ignores `ScrollToAsync`.

`VScrollView` inherits `ScrollView` and sets `Orientation` to `Vertical`. `HScrollView` sets it to `Horizontal`.

`HorizontalScrollBarVisibility` and `VerticalScrollBarVisibility` are `Default`, `Always`, or `Never`. `Never` hides the bar and still scrolls.

`ScrollX` and `ScrollY` follow the browser, in pixels. `ContentSize` is the scrollable content size. `Scrolled` reports user scrolls and programmatic scrolls.

`ScrollToAsync(x, y, animated)` moves to a pixel position. `ScrollToAsync(element, position, animated)` brings an element to `MakeVisible`, `Start`, `Center`, or `End`.

Give the scrolling axis a size, or the scroll view grows with its child and does not scroll. `Padding` insets the scrollport. `IsClippedToBounds` clips the outer frame, and the scrollport still scrolls.

```razor
<VScrollView Class="h-40">
    <VStack Spacing="SpacingScale.Md">
        <BoxView CornerRadius="RadiusScale.Md" Height="2.5rem" />
        <BoxView Color="BoxColor.Muted" CornerRadius="RadiusScale.Md" Height="2.5rem" />
    </VStack>
</VScrollView>
```

Sample: `/scroll`.

## FlexLayout

`ReactorStack.Layout.FlexLayout`. Lays children out with CSS flex.

| Parameter | Default | Values |
| --- | --- | --- |
| `Direction` | `Row` | `Row`, `RowReverse`, `Column`, `ColumnReverse` |
| `JustifyContent` | `Start` | `Start`, `Center`, `End`, `SpaceBetween`, `SpaceAround`, `SpaceEvenly` |
| `AlignItems` | `Stretch` | `Stretch`, `Start`, `Center`, `End` |
| `AlignContent` | `Stretch` | `Stretch`, `Start`, `Center`, `End`, `SpaceBetween`, `SpaceAround`, `SpaceEvenly` |
| `Wrap` | `NoWrap` | `NoWrap`, `Wrap`, `Reverse` |
| `Position` | `Relative` | `Relative`, `Absolute` |

`Position="FlexPosition.Absolute"` takes each child out of the line. `Padding` comes from `Layout`.

```razor
<FlexLayout Direction="FlexDirection.Row" JustifyContent="FlexJustify.SpaceBetween" Wrap="FlexWrap.Wrap">
    <BoxView Width="4rem" Height="2.5rem" />
    <BoxView Width="4rem" Height="2.5rem" />
</FlexLayout>
```

Sample: `/flexlayout`.

## AbsoluteLayout

`ReactorStack.Layout.AbsoluteLayout`. Places each child with `AbsoluteLayoutBounds` and `AbsoluteLayoutFlags` on that child.

Bounds are `x, y, width, height`, separated by a comma or a space. `Auto` keeps that side at the child's size. A proportional side is a fraction of the layout from 0 to 1. The flags are `None`, `XProportional`, `YProportional`, `WidthProportional`, `HeightProportional`, `PositionProportional`, `SizeProportional`, and `All`.

`Padding` comes from `Layout`. Give the layout a size. Absolute children do not give it one.

```razor
<AbsoluteLayout Width="16rem" Height="8rem">
    <BoxView AbsoluteLayoutBounds="0.5, 0.5, Auto, Auto"
             AbsoluteLayoutFlags="AbsoluteLayoutFlags.PositionProportional"
             Width="4rem"
             Height="2rem" />
</AbsoluteLayout>
```

Sample: `/absolutelayout`.

## CollectionView

`ReactorStack.Layout.CollectionView`. A `View` that lists items. It does not inherit `Layout`.

Set `TItem` to the item type. Set `TGroup` to `object` when the list is not grouped. When `IsGrouped` is true, `ItemsSource` lists the groups and each group enumerates its items.

`ItemTemplate` draws each item. Leave it unset and the item text is shown. `EmptyView` is the content when the source has no items. `Header` and `Footer` sit around the items.

`ItemsLayout` is `VerticalList` by default, or `HorizontalList`, `VerticalGrid`, or `HorizontalGrid`. `Span` is the column count of a vertical grid and the row count of a horizontal grid. A span below 1 is rejected. A list uses one column or one row.

`ItemSpacing` is the gap on a list, in pixels. `HorizontalItemSpacing` and `VerticalItemSpacing` are the gaps on a grid. A value below 0, or a value that is not finite, is rejected.

`SnapPointsType` is `None`, `Mandatory`, or `MandatorySingle`. The default is `None`. `SnapPointsAlignment` is `Start`, `Center`, or `End`. Scroll bar visibility matches `ScrollView`.

`RemainingItemsThreshold` reports through `OnRemainingItemsThresholdReached` when the items left past the viewport are at or under that count. The default is `-1`, which never reports. `ItemsUpdatingScrollMode` is `KeepScrollOffset`, `KeepItemsInView`, or `KeepLastItemInView`. The default keeps the offset.

`SelectionMode` is `None`, `Single`, or `Multiple`. `SelectedItem` and `SelectedItems` are the selection. `OnSelected` reports one item. `OnSelectedMany` reports the selected list. `OnSelectionChanged` reports `PreviousItems` and `CurrentItems`. The role is `listbox` when selection is on, and `list` when it is off.

`GroupHeaderTemplate` and `GroupFooterTemplate` draw a group. `CanReorderItems` lets a drag move an item when the source is a resizable list. The dragged item takes the index it is dropped on. `CanMixGroups` lets that drag cross groups. `OnReorderCompleted` runs after the move.

The items are in the DOM. The viewport needs a size on the scrolling axis, or the view grows with its items. `IsEnabled` false marks it inert.

```razor
<CollectionView TItem="string" TGroup="object" ItemsSource="names" ItemSpacing="8" SelectionMode="SelectionMode.Single" Height="12rem">
    <ItemTemplate Context="name">
        <Label Text="@name" />
    </ItemTemplate>
</CollectionView>
```

Sample: `/collectionview`.

## CarouselView

`ReactorStack.Layout.CarouselView`. A `View` that shows one page at a time. It does not inherit `CollectionView` or `Layout`.

`ItemsSource` lists the items. `ItemTemplate` draws each item. Leave it unset and the item text is shown. `EmptyView` is the content when the source has no items.

`ItemsLayout` is `HorizontalList` by default, or `VerticalList`. One item fills the viewport on the scrolling axis. A grid is rejected.

`Position` and `CurrentItem` name the same page. An index below 0, or past the last item, is rejected. An empty source keeps `Position` at 0 and `CurrentItem` null. Null `CurrentItem` follows `Position`. A `CurrentItem` that names another item is rejected. `OnPositionChanged` reports the previous and current index. `OnCurrentItemChanged` reports the previous and current item.

`Loop` wraps a drag past either end. `IsSwipeEnabled` defaults to true. The parent can still set `Position` when it is false. `IsScrollAnimated` defaults to true. False jumps. `IsBounceEnabled` defaults to true. False stops at the ends.

`PeekAreaInsets` reveals the neighboring pages. One length insets the cross axis. Four lengths are the left, top, right, and bottom. Unset shows one page flush. A value below 0, or a value that is not finite, is rejected.

`SnapPointsType` defaults to `MandatorySingle`. `SnapPointsAlignment` defaults to `Center`. Scroll bar visibility, `RemainingItemsThreshold`, and `ItemsUpdatingScrollMode` match `CollectionView`.

The items are in the DOM. The viewport needs a size on the scrolling axis, or the carousel grows with its items. `IsEnabled` false marks it inert, and a drag does not change the page.

```razor
<CarouselView TItem="string" ItemsSource="names" Position="index" Height="12rem">
    <ItemTemplate Context="name">
        <Label Text="@name" />
    </ItemTemplate>
</CarouselView>
```

Sample: `/carouselview`.

## Border

`ReactorStack.Layout.Border`. Wraps one child.

`Padding` is `Thickness`. `Stroke` is a CSS color and defaults to `--border`. `StrokeThickness` is the width in pixels and defaults to 1. A negative thickness, or a value that is not finite, is rejected. `StrokeShape` is one corner length, or four lengths for the top-left, top-right, bottom-left, and bottom-right. A number is pixels. Leave it unset and the radius reads `--radius`.

```razor
<Border Padding="SpacingScale.Md" StrokeThickness="2" StrokeShape="1rem">
    <Label Text="Inside" />
</Border>
```

Sample: `/border`.
