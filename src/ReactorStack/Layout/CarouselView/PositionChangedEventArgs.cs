namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// The page index before and after a move.
/// </summary>
/// <remarks>
/// Creates the event arguments for a page change.
/// </remarks>
public sealed class PositionChangedEventArgs(int previousPosition, int currentPosition) : EventArgs
{

    /// <summary>
    /// The index that was showing.
    /// </summary>
    public int PreviousPosition { get; } = previousPosition;

    /// <summary>
    /// The index that is showing.
    /// </summary>
    public int CurrentPosition { get; } = currentPosition;
}
