namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// How many items a collection can select. Matches Maui <c>SelectionMode</c>.
/// </summary>
public enum SelectionMode
{
    /// <summary>
    /// A click does not select.
    /// </summary>
    None,

    /// <summary>
    /// One item.
    /// </summary>
#pragma warning disable CA1720 // MauiReactor and MAUI use this name.
    Single,
#pragma warning restore CA1720

    /// <summary>
    /// Any number of items. A click toggles the item.
    /// </summary>
    Multiple,
}
