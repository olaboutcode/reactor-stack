namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// Where an element lands in the viewport. Matches Maui <c>ScrollToPosition</c>.
/// </summary>
public enum ScrollToPosition
{
    /// <summary>
    /// Scroll the minimum amount that makes the element visible.
    /// </summary>
    MakeVisible,

    /// <summary>
    /// Place the element at the start of the viewport.
    /// </summary>
    Start,

    /// <summary>
    /// Place the element at the center of the viewport.
    /// </summary>
    Center,

    /// <summary>
    /// Place the element at the end of the viewport.
    /// </summary>
    End,
}
