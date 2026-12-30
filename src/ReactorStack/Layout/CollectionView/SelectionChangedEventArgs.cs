namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// The selection before and after a change.
/// </summary>
public sealed class SelectionChangedEventArgs<TItem> : EventArgs
{
    /// <summary>
    /// Creates the args from the two selections.
    /// </summary>
    public SelectionChangedEventArgs(IReadOnlyList<TItem> previousItems, IReadOnlyList<TItem> currentItems)
    {
        PreviousItems = previousItems;
        CurrentItems = currentItems;
    }

    /// <summary>
    /// Items that were selected.
    /// </summary>
    public IReadOnlyList<TItem> PreviousItems { get; }

    /// <summary>
    /// Items that are selected.
    /// </summary>
    public IReadOnlyList<TItem> CurrentItems { get; }
}
