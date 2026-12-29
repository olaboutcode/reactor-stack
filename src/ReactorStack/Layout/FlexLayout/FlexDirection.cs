namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// Direction of the main axis.
/// </summary>
public enum FlexDirection
{
    /// <summary>
    /// Stack children down the column.
    /// </summary>
    Column,

    /// <summary>
    /// Stack children up the column.
    /// </summary>
    ColumnReverse,

    /// <summary>
    /// Lay children out in a row. This is the default.
    /// </summary>
    Row,

    /// <summary>
    /// Lay children out in a row, from the end.
    /// </summary>
    RowReverse,
}
