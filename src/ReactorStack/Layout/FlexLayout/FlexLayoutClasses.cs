using ReactorStack.Primitives;

namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// Tailwind class strings for <see cref="FlexLayout"/>. Direction, alignment, and wrap are CSS flex.
/// </summary>
internal static class FlexLayoutClasses
{
    public static string Build(
        FlexDirection direction,
        FlexJustify justifyContent,
        FlexAlignContent alignContent,
        FlexAlignItems alignItems,
        FlexPosition position,
        FlexWrap wrap,
        LayoutOptions horizontal,
        LayoutOptions vertical,
        LayoutSpacing padding,
        string? extra)
    {
        string?[] parts =
        [
            "flex",
            "reactor-flex",
            Direction(direction),
            Wrap(wrap),
            Justify(justifyContent),
            Items(alignItems),
            Content(alignContent),
            Position(position),
            ClassList.Align("justify-self", horizontal),
            ClassList.Align("self", vertical),
            ClassList.Pad(padding),
        ];
        return ClassList.Join(extra, parts);
    }

    private static string Direction(FlexDirection direction) => direction switch
    {
        FlexDirection.Column => "flex-col",
        FlexDirection.ColumnReverse => "flex-col-reverse",
        FlexDirection.Row => "flex-row",
        FlexDirection.RowReverse => "flex-row-reverse",
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Direction is not a flex direction."),
    };

    private static string Justify(FlexJustify justifyContent) => justifyContent switch
    {
        FlexJustify.Start => "justify-start",
        FlexJustify.Center => "justify-center",
        FlexJustify.End => "justify-end",
        FlexJustify.SpaceBetween => "justify-between",
        FlexJustify.SpaceAround => "justify-around",
        FlexJustify.SpaceEvenly => "justify-evenly",
        _ => throw new ArgumentOutOfRangeException(nameof(justifyContent), justifyContent, "Justify content is not a flex justification."),
    };

    private static string Content(FlexAlignContent alignContent) => alignContent switch
    {
        FlexAlignContent.Stretch => "content-stretch",
        FlexAlignContent.Center => "content-center",
        FlexAlignContent.Start => "content-start",
        FlexAlignContent.End => "content-end",
        FlexAlignContent.SpaceBetween => "content-between",
        FlexAlignContent.SpaceAround => "content-around",
        FlexAlignContent.SpaceEvenly => "content-evenly",
        _ => throw new ArgumentOutOfRangeException(nameof(alignContent), alignContent, "Align content is not a flex line alignment."),
    };

    private static string Items(FlexAlignItems alignItems) => alignItems switch
    {
        FlexAlignItems.Stretch => "items-stretch",
        FlexAlignItems.Center => "items-center",
        FlexAlignItems.Start => "items-start",
        FlexAlignItems.End => "items-end",
        _ => throw new ArgumentOutOfRangeException(nameof(alignItems), alignItems, "Align items is not a flex item alignment."),
    };

    private static string? Position(FlexPosition position) => position switch
    {
        FlexPosition.Relative => null,
        FlexPosition.Absolute => "relative reactor-flex-absolute",
        _ => throw new ArgumentOutOfRangeException(nameof(position), position, "Position is not a flex position."),
    };

    private static string Wrap(FlexWrap wrap) => wrap switch
    {
        FlexWrap.NoWrap => "flex-nowrap",
        FlexWrap.Wrap => "flex-wrap",
        FlexWrap.Reverse => "flex-wrap-reverse",
        _ => throw new ArgumentOutOfRangeException(nameof(wrap), wrap, "Wrap is not a flex wrap."),
    };
}
