namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Where the viewport stays when items are added or removed. Matches Maui <c>ItemsUpdatingScrollMode</c>.
/// </summary>
public enum ItemsUpdatingScrollMode
{
    /// <summary>
    /// Keep the scroll offset.
    /// </summary>
    KeepScrollOffset,

    /// <summary>
    /// Keep the items that were in view. Content added at the start shifts the offset.
    /// </summary>
    KeepItemsInView,

    /// <summary>
    /// Scroll to the last item.
    /// </summary>
    KeepLastItemInView,
}
