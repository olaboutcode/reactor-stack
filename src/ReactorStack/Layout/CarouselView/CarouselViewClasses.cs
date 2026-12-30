using System.Globalization;

using ReactorStack.Layout.CollectionView;
using ReactorStack.Layout.ScrollView;
using ReactorStack.Primitives;

namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// Tailwind classes and checks for <see cref="CarouselView{TItem}"/>.
/// </summary>
internal static class CarouselViewClasses
{
    /// <summary>
    /// Empty-state classes.
    /// </summary>
    public const string Empty = "px-[var(--spacing-sm)] py-[var(--spacing-xs)] text-sm text-[hsl(var(--muted-foreground))]";

    /// <summary>
    /// Rejects a layout, a peek, a threshold, or an enum this view does not define.
    /// </summary>
    public static void Check(
        ItemsLayout layout,
        string? peek,
        SnapPointsType snap,
        SnapPointsAlignment align,
        ScrollBarVisibility horizontal,
        ScrollBarVisibility vertical,
        int threshold,
        ItemsUpdatingScrollMode mode)
    {
        var axis = Axis(layout);
        _ = PeekInsets.Parse(peek, string.Equals(axis, "x", StringComparison.Ordinal));
        _ = SnapToken(snap);
        _ = AlignToken(align);
        _ = Scroll(horizontal, "x");
        _ = Scroll(vertical, "y");
        if (threshold < -1)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), threshold, "Remaining items threshold is -1 or more.");
        }

        _ = Mode(mode);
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
            "overflow-hidden",
            Place("justify-self", horizontal),
            Place("self", vertical),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// Classes for the scrolling viewport. One item fills the scrolling axis.
    /// </summary>
    public static string Port(
        ItemsLayout layout,
        bool swipe,
        ScrollBarVisibility horizontal,
        ScrollBarVisibility vertical,
        SnapPointsType snap)
    {
        var axis = Axis(layout);
        string?[] parts =
        [
            "h-full",
            "w-full",
            "min-h-0",
            "min-w-0",
            "items-start",
            string.Equals(axis, "y", StringComparison.Ordinal) ? "flex flex-col" : "flex flex-row",
            swipe ? MainScroll(axis, horizontal, vertical) : "overflow-hidden",
            swipe ? CrossScroll(axis) : null,
            swipe ? Hide(axis, horizontal, vertical) : null,
            swipe ? SnapType(axis, snap) : null,
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// Inline scroll behavior, overscroll, and peek padding.
    /// </summary>
    public static string PortStyle(bool animated, bool bounce, double left, double top, double right, double bottom)
    {
        var behavior = animated ? "smooth" : "auto";
        var overscroll = bounce ? "auto" : "none";
        return $"scroll-behavior: {behavior}; overscroll-behavior: {overscroll}; scroll-padding: {Css(top)} {Css(right)} {Css(bottom)} {Css(left)};";
    }

    /// <summary>
    /// Classes for one page.
    /// </summary>
    public static string Item(SnapPointsType snap, SnapPointsAlignment align)
    {
        string?[] parts =
        [
            "min-h-0",
            "min-w-0",
            "shrink-0",
            "rounded-[var(--radius)]",
            "px-[var(--spacing-sm)]",
            "py-[var(--spacing-xs)]",
            "text-sm",
            "text-[hsl(var(--foreground))]",
            SnapAlign(snap, align),
            SnapStop(snap),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    /// <summary>
    /// Inline size for one page. The scrolling axis leaves room for the peek.
    /// </summary>
    public static string ItemStyle(ItemsLayout layout, double left, double top, double right, double bottom)
    {
        var horizontal = string.Equals(Axis(layout), "x", StringComparison.Ordinal);
        var main = horizontal ? Span(left, right) : Span(top, bottom);
        var cross = horizontal ? Span(top, bottom) : Span(left, right);
        var edge = horizontal ? top : left;
        var margin = edge == 0 ? "" : horizontal ? $" margin-top: {Css(edge)};" : $" margin-left: {Css(edge)};";
        return horizontal
            ? $"flex: 0 0 {main}; height: {cross};{margin}"
            : $"flex: 0 0 {main}; width: {cross};{margin}";
    }

    /// <summary>
    /// <c>x</c> for a horizontal list, <c>y</c> for a vertical list.
    /// </summary>
    public static string Axis(ItemsLayout layout) => layout switch
    {
        ItemsLayout.HorizontalList => "x",
        ItemsLayout.VerticalList => "y",
        ItemsLayout.VerticalGrid or ItemsLayout.HorizontalGrid => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is a list."),
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Layout is not an items layout."),
    };

    /// <summary>
    /// Snap alignment token written on the viewport.
    /// </summary>
    public static string AlignName(SnapPointsAlignment align) => AlignToken(align);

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
        return (Math.Max(0, top + (vertical ? delta : 0)), Math.Max(0, left + (vertical ? 0 : delta)));
    }

    private static string MainScroll(string axis, ScrollBarVisibility horizontal, ScrollBarVisibility vertical) =>
        string.Equals(axis, "y", StringComparison.Ordinal) ? Scroll(vertical, "y") : Scroll(horizontal, "x");

    private static string CrossScroll(string axis) =>
        string.Equals(axis, "y", StringComparison.Ordinal) ? "overflow-x-hidden" : "overflow-y-hidden";

    private static string? Hide(string axis, ScrollBarVisibility horizontal, ScrollBarVisibility vertical)
    {
        var visibility = string.Equals(axis, "y", StringComparison.Ordinal) ? vertical : horizontal;
        return visibility == ScrollBarVisibility.Never ? "[scrollbar-width:none]" : null;
    }

    private static string Scroll(ScrollBarVisibility visibility, string axis) => visibility switch
    {
        ScrollBarVisibility.Default or ScrollBarVisibility.Never => $"overflow-{axis}-auto",
        ScrollBarVisibility.Always => $"overflow-{axis}-scroll",
        _ => throw new ArgumentOutOfRangeException(nameof(visibility), visibility, "Visibility is not a scroll bar visibility."),
    };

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

    private static string Mode(ItemsUpdatingScrollMode mode) => mode switch
    {
        ItemsUpdatingScrollMode.KeepScrollOffset => "offset",
        ItemsUpdatingScrollMode.KeepItemsInView => "items",
        ItemsUpdatingScrollMode.KeepLastItemInView => "last",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Mode is not an items updating scroll mode."),
    };

    private static string Span(double start, double end) =>
        start == 0 && end == 0 ? "100%" : $"calc(100% - {Css(start)} - {Css(end)})";

    private static string Css(double value) => value.ToString("0.####", CultureInfo.InvariantCulture) + "px";

    private static string Place(string kind, LayoutOptions options) => options.Alignment switch
    {
        LayoutAlignment.Start => $"{kind}-start",
        LayoutAlignment.Center => $"{kind}-center",
        LayoutAlignment.End => $"{kind}-end",
        LayoutAlignment.Fill => $"{kind}-stretch",
        _ => throw new ArgumentOutOfRangeException(nameof(options), options.Alignment, "Alignment is not a layout alignment."),
    };
}
