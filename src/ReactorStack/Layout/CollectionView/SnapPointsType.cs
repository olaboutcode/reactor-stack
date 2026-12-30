namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// How a scroll settles on an item. Matches Maui <c>SnapPointsType</c>.
/// </summary>
public enum SnapPointsType
{
    /// <summary>
    /// The scroll stops where the gesture leaves it.
    /// </summary>
    None,

    /// <summary>
    /// The scroll rests on an item.
    /// </summary>
    Mandatory,

    /// <summary>
    /// The scroll rests on an item and does not skip one.
    /// </summary>
    MandatorySingle,
}
