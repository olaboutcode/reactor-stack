namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Which edge of an item the scroll rests on. Matches Maui <c>SnapPointsAlignment</c>.
/// </summary>
public enum SnapPointsAlignment
{
    /// <summary>
    /// Rest on the start of the item.
    /// </summary>
    Start,

    /// <summary>
    /// Rest on the center of the item.
    /// </summary>
    Center,

    /// <summary>
    /// Rest on the end of the item.
    /// </summary>
    End,
}
