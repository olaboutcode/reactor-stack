namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// Where this scroll view sits in its parent. Matches Maui <c>LayoutAlignment</c>.
/// </summary>
public enum ScrollAlignment
{
    /// <summary>
    /// Pack at the start of the parent.
    /// </summary>
    Start,

    /// <summary>
    /// Pack at the center of the parent.
    /// </summary>
    Center,

    /// <summary>
    /// Pack at the end of the parent.
    /// </summary>
    End,

    /// <summary>
    /// Take the parent's size on this axis.
    /// </summary>
    Fill,
}
