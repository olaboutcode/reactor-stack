namespace ReactorStack.Primitives;

/// <summary>
/// Which way the view flows. <see cref="MatchParent"/> follows the parent.
/// </summary>
public enum FlowDirection
{
    /// <summary>
    /// Follow the parent. The <c>dir</c> attribute stays unset.
    /// </summary>
    MatchParent,

    /// <summary>
    /// Left to right.
    /// </summary>
    LeftToRight,

    /// <summary>
    /// Right to left.
    /// </summary>
    RightToLeft,
}
