namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// When a scroll bar is visible. Matches Maui <c>ScrollBarVisibility</c>.
/// </summary>
public enum ScrollBarVisibility
{
    /// <summary>
    /// Show the bar the way the browser does, when the content overflows.
    /// </summary>
    Default,

    /// <summary>
    /// Show the bar even when the content fits.
    /// </summary>
    Always,

    /// <summary>
    /// Hide the bar. The content can still scroll.
    /// </summary>
    Never,
}
