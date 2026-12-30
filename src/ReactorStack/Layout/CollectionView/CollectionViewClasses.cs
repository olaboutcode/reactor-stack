using System.Globalization;

using ReactorStack.Layout.ScrollView;
using ReactorStack.Primitives;

namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Tailwind classes and checks for <see cref="CollectionView{TItem, TGroup}"/>.
/// </summary>
internal static class CollectionViewClasses
{
    /// <summary>
    /// Group label classes.
    /// </summary>
    public const string GroupText = "px-[var(--spacing-sm)] text-xs font-medium text-[hsl(var(--muted-foreground))]";

    /// <summary>
    /// Empty-state classes.
    /// </summary>
    public const string Empty = "px-[var(--spacing-sm)] py-[var(--spacing-xs)] text-sm text-[hsl(var(--muted-foreground))]";

    /// <summary>
    /// Rejects a span, a spacing, a threshold, or an enum this view does not define.
    /// </summary>
    public static void Check(
        ItemsLayout layout,
        int span,
        double itemSpacing,
        double horizontalSpacing,
        double verticalSpacing,
        SnapPointsType snap,
        SnapPointsAlignment align,
        ScrollBarVisibility horizontal,
        ScrollBarVisibility vertical,
        int threshold,
        ItemsUpdatingScrollMode mode,
        SelectionMode selection)
    {
        _ = Axis(layout);
        if (span < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(span), span, "Span is at least 1.");
        }

        Length(itemSpacing, nameof(itemSpacing), "Item spacing is zero or more.");
        Length(horizontalSpacing, nameof(horizontalSpacing), "Horizontal item spacing is zero or more.");
        Length(verticalSpacing, nameof(verticalSpacing), "Vertical item spacing is zero or more.");
        _ = SnapToken(snap);
        _ = AlignToken(align);
        _ = Scroll(horizontal, "x");
        _ = Scroll(vertical, "y");
        if (threshold < -1)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), threshold, "Remaining items threshold is -1 or more.");
        }

        _ = Mode(mode);
        _ = Role(selection);
    }

    /// <summary>
    /// Classes for the root. Alignment matches the other views.
    /// </summary>
    public static string Frame(LayoutOptions horizontal, LayoutOptions vertical, string? extra)
    {
        string?[] parts =
        [
            "min-h-0",
            "min-w-0",
            Place("justify-self", horizontal),
            Place("self", vertical),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// Classes for the scrolling viewport.
    /// </summary>
    public static string Port(ItemsLayout layout, ScrollBarVisibility horizontal, ScrollBarVisibility vertical, SnapPointsType snap)
    {
        var axis = Axis(layout);
        string?[] parts =
        [
            "h-full",
            "w-full",
            "min-h-0",
            "min-w-0",
            string.Equals(axis, "y", StringComparison.Ordinal) ? Scroll(vertical, "y") : "overflow-y-hidden",
            string.Equals(axis, "x", StringComparison.Ordinal) ? Scroll(horizontal, "x") : "overflow-x-hidden",
            Hide(axis, horizontal, vertical),
            SnapType(axis, snap),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// Classes for the stack of sections.
    /// </summary>
    public static string Stack(ItemsLayout layout) => layout switch
    {
        ItemsLayout.VerticalList or ItemsLayout.VerticalGrid => "flex flex-col",
        ItemsLayout.HorizontalList or ItemsLayout.HorizontalGrid => "flex w-max flex-row",
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
    };

    /// <summary>
    /// Classes for one group.
    /// </summary>
    public static string Section(ItemsLayout layout) => Stack(layout);

    /// <summary>
    /// Classes for the items inside a section.
    /// </summary>
    public static string Items(ItemsLayout layout) => layout switch
    {
        ItemsLayout.VerticalList => "flex flex-col",
        ItemsLayout.HorizontalList => "flex w-max flex-row",
        ItemsLayout.VerticalGrid => "grid",
        ItemsLayout.HorizontalGrid => "grid w-max",
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
    };

    /// <summary>
    /// Inline gap for the stack of sections. Null when the gap is zero.
    /// </summary>
    public static string? StackStyle(ItemsLayout layout, double itemSpacing, double horizontalSpacing, double verticalSpacing)
    {
        var spacing = layout switch
        {
            ItemsLayout.VerticalList or ItemsLayout.HorizontalList => itemSpacing,
            ItemsLayout.VerticalGrid => verticalSpacing,
            ItemsLayout.HorizontalGrid => horizontalSpacing,
            _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
        };
        return Gap(spacing);
    }

    /// <summary>
    /// Inline layout for the items. A list uses the gap. A grid uses the span and both gaps.
    /// </summary>
    public static string? ItemsStyle(ItemsLayout layout, int span, double itemSpacing, double horizontalSpacing, double verticalSpacing) =>
        layout switch
        {
            ItemsLayout.VerticalList or ItemsLayout.HorizontalList => Gap(itemSpacing),
            ItemsLayout.VerticalGrid => Columns(span, horizontalSpacing, verticalSpacing),
            ItemsLayout.HorizontalGrid => Rows(span, horizontalSpacing, verticalSpacing),
            _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
        };

    /// <summary>
    /// Classes for one item.
    /// </summary>
    public static string Item(bool selected, bool selectable, SnapPointsType snap, SnapPointsAlignment align)
    {
        string?[] parts =
        [
            "min-w-0",
            "rounded-[var(--radius)]",
            "px-[var(--spacing-sm)]",
            "py-[var(--spacing-xs)]",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            selected ? "bg-[hsl(var(--muted))]" : null,
            selectable ? "cursor-pointer" : null,
            SnapAlign(snap, align),
            SnapStop(snap),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// <c>list</c> when selection is off, <c>listbox</c> when it is on.
    /// </summary>
    public static string Role(SelectionMode mode) => mode switch
    {
        SelectionMode.None => "list",
        SelectionMode.Single or SelectionMode.Multiple => "listbox",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Selection is not a selection mode."),
    };

    /// <summary>
    /// <c>listitem</c> or <c>option</c>, matching <see cref="Role"/>.
    /// </summary>
    public static string ItemRole(SelectionMode mode) => mode switch
    {
        SelectionMode.None => "listitem",
        SelectionMode.Single or SelectionMode.Multiple => "option",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Selection is not a selection mode."),
    };

    /// <summary>
    /// <c>y</c> for a vertical layout, <c>x</c> for a horizontal layout.
    /// </summary>
    public static string Axis(ItemsLayout layout) => layout switch
    {
        ItemsLayout.VerticalList or ItemsLayout.VerticalGrid => "y",
        ItemsLayout.HorizontalList or ItemsLayout.HorizontalGrid => "x",
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
    };

    /// <summary>
    /// The scroll offset after items change. <paramref name="shift"/> is true when the first item changed.
    /// </summary>
    public static (double Top, double Left) ScrollOffset(
        ItemsUpdatingScrollMode mode,
        bool vertical,
        bool shift,
        double top,
        double left,
        double previousExtent,
        double nextExtent,
        double viewport)
    {
        if (mode == ItemsUpdatingScrollMode.KeepScrollOffset)
        {
            return (top, left);
        }

        if (mode == ItemsUpdatingScrollMode.KeepLastItemInView)
        {
            var end = Math.Max(0, nextExtent - viewport);
            return vertical ? (end, left) : (top, end);
        }

        _ = Mode(mode);
        if (!shift)
        {
            return (top, left);
        }

        var delta = nextExtent - previousExtent;
        var nextTop = Math.Max(0, top + (vertical ? delta : 0));
        var nextLeft = Math.Max(0, left + (vertical ? 0 : delta));
        return (nextTop, nextLeft);
    }

    private static string Mode(ItemsUpdatingScrollMode mode) => mode switch
    {
        ItemsUpdatingScrollMode.KeepScrollOffset => "offset",
        ItemsUpdatingScrollMode.KeepItemsInView => "items",
        ItemsUpdatingScrollMode.KeepLastItemInView => "last",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode is not an items updating scroll mode."),
    };

    private static string? Gap(double spacing) =>
        spacing == 0 ? null : $"gap: {Css(spacing)};";

    private static string Columns(int span, double horizontal, double vertical) =>
        $"grid-template-columns: repeat({span}, minmax(0, 1fr));{Gaps(horizontal, vertical)}";

    private static string Rows(int span, double horizontal, double vertical) =>
        $"grid-template-rows: repeat({span}, auto); grid-auto-flow: column;{Gaps(horizontal, vertical)}";

    private static string Gaps(double horizontal, double vertical) =>
        $" column-gap: {Css(horizontal)}; row-gap: {Css(vertical)};";

    private static string Css(double value) =>
        value.ToString("0.####", CultureInfo.InvariantCulture) + "px";

    private static void Length(double value, string name, string message)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(name, value, message);
        }
    }

    private static string Scroll(ScrollBarVisibility visibility, string axis) => visibility switch
    {
        ScrollBarVisibility.Default or ScrollBarVisibility.Never => $"overflow-{axis}-auto",
        ScrollBarVisibility.Always => $"overflow-{axis}-scroll",
        _ => throw new ArgumentOutOfRangeException(nameof(visibility), visibility, "Visibility is not a scroll bar visibility."),
    };

    private static string? Hide(string axis, ScrollBarVisibility horizontal, ScrollBarVisibility vertical)
    {
        var visibility = string.Equals(axis, "y", StringComparison.Ordinal) ? vertical : horizontal;
        return visibility == ScrollBarVisibility.Never ? "[scrollbar-width:none]" : null;
    }

    private static string? SnapType(string axis, SnapPointsType snap) => snap switch
    {
        SnapPointsType.None => null,
        SnapPointsType.Mandatory or SnapPointsType.MandatorySingle => $"[scroll-snap-type:{axis}_mandatory]",
        _ => throw new ArgumentOutOfRangeException(nameof(snap), snap, "Snap is not a snap point type."),
    };

    private static string SnapToken(SnapPointsType snap) => snap switch
    {
        SnapPointsType.None => "none",
        SnapPointsType.Mandatory => "mandatory",
        SnapPointsType.MandatorySingle => "single",
        _ => throw new ArgumentOutOfRangeException(nameof(snap), snap, "Snap is not a snap point type."),
    };

    private static string? SnapAlign(SnapPointsType snap, SnapPointsAlignment align) =>
        snap == SnapPointsType.None ? null : $"[scroll-snap-align:{AlignToken(align)}]";

    private static string? SnapStop(SnapPointsType snap) => snap switch
    {
        SnapPointsType.MandatorySingle => "[scroll-snap-stop:always]",
        SnapPointsType.None or SnapPointsType.Mandatory => null,
        _ => throw new ArgumentOutOfRangeException(nameof(snap), snap, "Snap is not a snap point type."),
    };

    private static string AlignToken(SnapPointsAlignment align) => align switch
    {
        SnapPointsAlignment.Start => "start",
        SnapPointsAlignment.Center => "center",
        SnapPointsAlignment.End => "end",
        _ => throw new ArgumentOutOfRangeException(nameof(align), align, "Alignment is not a snap alignment."),
    };

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
