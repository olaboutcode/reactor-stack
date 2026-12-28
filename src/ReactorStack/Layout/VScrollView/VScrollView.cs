namespace ReactorStack.Layout.VScrollView;

/// <summary>
/// A scroll view that scrolls vertically.
/// </summary>
#pragma warning disable MA0049 // The component name matches its folder, which is the namespace.
public class VScrollView : global::ReactorStack.Layout.ScrollView.ScrollView
{
    /// <summary>
    /// Creates a scroll view whose orientation is vertical.
    /// </summary>
    public VScrollView() => Orientation = global::ReactorStack.Layout.ScrollView.ScrollOrientation.Vertical;
}
