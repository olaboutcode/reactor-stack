namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// How wrapped lines share space on the cross axis.
/// </summary>
public enum FlexAlignContent
{
    /// <summary>
    /// Stretch the lines to fill the cross axis. This is the default.
    /// </summary>
    Stretch,

    /// <summary>
    /// Pack the lines at the center.
    /// </summary>
    Center,

    /// <summary>
    /// Pack the lines at the start.
    /// </summary>
    Start,

    /// <summary>
    /// Pack the lines at the end.
    /// </summary>
    End,

    /// <summary>
    /// Spread the lines from the start to the end.
    /// </summary>
    SpaceBetween,

    /// <summary>
    /// Spread the lines with equal space around each one.
    /// </summary>
    SpaceAround,

    /// <summary>
    /// Spread the lines with equal space between and around them.
    /// </summary>
    SpaceEvenly,
}
