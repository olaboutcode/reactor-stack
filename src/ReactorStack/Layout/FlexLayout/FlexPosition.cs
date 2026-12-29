namespace ReactorStack.Layout.FlexLayout;

/// <summary>
/// How children are positioned in the layout.
/// </summary>
public enum FlexPosition
{
    /// <summary>
    /// Place each child after the previous one. This is the default.
    /// </summary>
    Relative,

    /// <summary>
    /// Take each child out of the line.
    /// </summary>
    Absolute,
}
