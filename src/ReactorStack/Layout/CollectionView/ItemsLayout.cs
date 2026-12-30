namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// How a collection arranges its items.
/// </summary>
public enum ItemsLayout
{
    /// <summary>
    /// One column, from the top.
    /// </summary>
    VerticalList,

    /// <summary>
    /// One row, from the start.
    /// </summary>
    HorizontalList,

    /// <summary>
    /// A grid that fills across, then down. <c>Span</c> is the column count.
    /// </summary>
    VerticalGrid,

    /// <summary>
    /// A grid that fills down, then across. <c>Span</c> is the row count.
    /// </summary>
    HorizontalGrid,
}
