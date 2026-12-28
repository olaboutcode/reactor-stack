using ReactorStack.Primitives;

namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// Tailwind class strings for <see cref="ScrollView"/>. Padding reads the theme spacing variables.
/// </summary>
internal static class ScrollClasses
{
    public static string Frame(LayoutOptions horizontal, LayoutOptions vertical, LayoutSpacing padding, string? extra)
    {
        string?[] parts =
        [
            "min-h-0",
            "min-w-0",
            Place("justify-self", horizontal),
            Place("self", vertical),
            Pad(padding),
            string.IsNullOrWhiteSpace(extra) ? null : extra.Trim(),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Port(ScrollOrientation orientation, ScrollBarVisibility horizontal, ScrollBarVisibility vertical)
    {
        string?[] parts =
        [
            "grid",
            "h-full",
            "w-full",
            "min-h-0",
            "min-w-0",
            Axis("x", ScrollsHorizontally(orientation), horizontal),
            Axis("y", ScrollsVertically(orientation), vertical),
            Tracks(orientation),
            HideBars(orientation, horizontal, vertical),
        ];
        return string.Join(' ', parts.OfType<string>());
    }

    public static string Block(ScrollOrientation orientation, ScrollToPosition position) => orientation switch
    {
        ScrollOrientation.Vertical or ScrollOrientation.Both => Align(position),
        ScrollOrientation.Horizontal or ScrollOrientation.Neither => "nearest",
        _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation is not a scroll orientation."),
    };

    public static string Inline(ScrollOrientation orientation, ScrollToPosition position) => orientation switch
    {
        ScrollOrientation.Horizontal or ScrollOrientation.Both => Align(position),
        ScrollOrientation.Vertical or ScrollOrientation.Neither => "nearest",
        _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation is not a scroll orientation."),
    };

    private static string Tracks(ScrollOrientation orientation) => orientation switch
    {
        ScrollOrientation.Vertical => "grid-cols-1 grid-rows-[minmax(100%,max-content)]",
        ScrollOrientation.Horizontal => "grid-cols-[minmax(100%,max-content)] grid-rows-1",
        ScrollOrientation.Both => "grid-cols-[minmax(100%,max-content)] grid-rows-[minmax(100%,max-content)]",
        ScrollOrientation.Neither => "grid-cols-1 grid-rows-1",
        _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation is not a scroll orientation."),
    };

    private static bool ScrollsHorizontally(ScrollOrientation orientation) => orientation switch
    {
        ScrollOrientation.Horizontal or ScrollOrientation.Both => true,
        ScrollOrientation.Vertical or ScrollOrientation.Neither => false,
        _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation is not a scroll orientation."),
    };

    private static bool ScrollsVertically(ScrollOrientation orientation) => orientation switch
    {
        ScrollOrientation.Vertical or ScrollOrientation.Both => true,
        ScrollOrientation.Horizontal or ScrollOrientation.Neither => false,
        _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, "Orientation is not a scroll orientation."),
    };

    private static string Axis(string axis, bool scrolls, ScrollBarVisibility visibility) =>
        scrolls ? Bar(axis, visibility) : $"overflow-{axis}-hidden";

    private static string Bar(string axis, ScrollBarVisibility visibility) => visibility switch
    {
        ScrollBarVisibility.Default or ScrollBarVisibility.Never => $"overflow-{axis}-auto",
        ScrollBarVisibility.Always => $"overflow-{axis}-scroll",
        _ => throw new ArgumentOutOfRangeException(nameof(visibility), visibility, "Visibility is not a scroll bar visibility."),
    };

    private static string? HideBars(ScrollOrientation orientation, ScrollBarVisibility horizontal, ScrollBarVisibility vertical) =>
        HidesBars(orientation, horizontal, vertical) ? "[scrollbar-width:none]" : null;

    private static bool HidesBars(ScrollOrientation orientation, ScrollBarVisibility horizontal, ScrollBarVisibility vertical)
    {
        var horizontalScrolls = ScrollsHorizontally(orientation);
        var verticalScrolls = ScrollsVertically(orientation);
        var horizontalHidden = !horizontalScrolls || horizontal == ScrollBarVisibility.Never;
        var verticalHidden = !verticalScrolls || vertical == ScrollBarVisibility.Never;
        return (horizontalScrolls || verticalScrolls) && horizontalHidden && verticalHidden;
    }

    private static string Align(ScrollToPosition position) => position switch
    {
        ScrollToPosition.MakeVisible => "nearest",
        ScrollToPosition.Start => "start",
        ScrollToPosition.Center => "center",
        ScrollToPosition.End => "end",
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, "Position is not a scroll position."),
    };

    private static string? Pad(LayoutSpacing spacing) => spacing switch
    {
        LayoutSpacing.None => null,
        LayoutSpacing.Xs => "p-[var(--spacing-xs)]",
        LayoutSpacing.Sm => "p-[var(--spacing-sm)]",
        LayoutSpacing.Md => "p-[var(--spacing-md)]",
        LayoutSpacing.Lg => "p-[var(--spacing-lg)]",
        LayoutSpacing.Xl => "p-[var(--spacing-xl)]",
        _ => throw new ArgumentOutOfRangeException(nameof(spacing), spacing, "Padding is not a theme step."),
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
