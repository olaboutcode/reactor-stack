namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// The item before and after a page change.
/// </summary>
/// <remarks>
/// Creates the event arguments for an item change.
/// </remarks>
public sealed class CurrentItemChangedEventArgs<TItem>(TItem? previousItem, TItem? currentItem) : EventArgs
{

    /// <summary>
    /// The item that was showing.
    /// </summary>
    public TItem? PreviousItem { get; } = previousItem;

    /// <summary>
    /// The item that is showing.
    /// </summary>
    public TItem? CurrentItem { get; } = currentItem;
}
