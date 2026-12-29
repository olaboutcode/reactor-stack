namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// How free space is shared along the main axis.
/// </summary>
public enum FlexJustify
{
    /// <summary>
    /// Pack children at the start. This is the default.
    /// </summary>
    Start,

    /// <summary>
    /// Pack children at the center.
    /// </summary>
    Center,

    /// <summary>
    /// Pack children at the end.
    /// </summary>
    End,

    /// <summary>
    /// Spread children from the start to the end.
    /// </summary>
    SpaceBetween,

    /// <summary>
    /// Spread children with equal space around each one.
    /// </summary>
    SpaceAround,

    /// <summary>
    /// Spread children with equal space between and around them.
    /// </summary>
    SpaceEvenly,
}
