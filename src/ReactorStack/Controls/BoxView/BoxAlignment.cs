namespace ReactorStack.Controls.BoxView;

/// <summary>
/// Where this box sits in its parent. Matches Maui <c>LayoutAlignment</c>.
/// </summary>
public enum BoxAlignment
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
