namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// Scroll position reported by <see cref="ScrollView.Scrolled"/>.
/// </summary>
public sealed class ScrolledEventArgs : EventArgs
{
    /// <summary>
    /// Creates the event arguments for a scroll position.
    /// </summary>
    public ScrolledEventArgs(double scrollX, double scrollY)
    {
        ScrollX = scrollX;
        ScrollY = scrollY;
    }

    /// <summary>
    /// Horizontal scroll position, in pixels.
    /// </summary>
    public double ScrollX { get; }

    /// <summary>
    /// Vertical scroll position, in pixels.
    /// </summary>
    public double ScrollY { get; }
}
