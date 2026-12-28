namespace ReactorStack.Layout.HScrollView;

/// <summary>
/// A scroll view that scrolls horizontally.
/// </summary>
#pragma warning disable MA0049 // The component name matches its folder, which is the namespace.
public class HScrollView : global::ReactorStack.Layout.ScrollView.ScrollView
{
    /// <summary>
    /// Creates a scroll view whose orientation is horizontal.
    /// </summary>
    public HScrollView() => Orientation = global::ReactorStack.Layout.ScrollView.ScrollOrientation.Horizontal;
}
