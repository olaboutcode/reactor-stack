namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// Whether children stay on one line.
/// </summary>
public enum FlexWrap
{
    /// <summary>
    /// Keep children on one line. This is the default.
    /// </summary>
    NoWrap,

    /// <summary>
    /// Move children onto the next line.
    /// </summary>
    Wrap,

    /// <summary>
    /// Move children onto the next line, from the end.
    /// </summary>
    Reverse,
}
