namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// A scroll view that scrolls vertically.
/// </summary>
public class VScrollView : ScrollView
{
    /// <summary>
    /// Creates a scroll view whose orientation is vertical.
    /// </summary>
    public VScrollView() => Orientation = ScrollOrientation.Vertical;
}
