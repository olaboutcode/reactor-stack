namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// One page in the scroller. A clone repeats an end item so a loop can wrap.
/// </summary>
/// <remarks>
/// Creates a page.
/// </remarks>
internal sealed class CarouselSlot<TItem>(int index, TItem item, bool clone)
{

    /// <summary>
    /// Index of the item in the source.
    /// </summary>
    public int Index { get; } = index;

    /// <summary>
    /// The item drawn on this page.
    /// </summary>
    public TItem Item { get; } = item;

    /// <summary>
    /// True when this page repeats an end item for <c>Loop</c>.
    /// </summary>
    public bool Clone { get; } = clone;
}
