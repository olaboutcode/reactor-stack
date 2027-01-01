namespace ReactorStack.Theme;

/// <summary>
/// A step on the radius scale. None is square.
/// </summary>
public enum RadiusScale
{
    /// <summary>
    /// Square corners.
    /// </summary>
    None,

    /// <summary>
    /// Theme small radius, <c>--radius-sm</c>.
    /// </summary>
    Sm,

    /// <summary>
    /// Theme medium radius, <c>--radius</c>.
    /// </summary>
    Md,

    /// <summary>
    /// Theme large radius, <c>--radius-lg</c>.
    /// </summary>
    Lg,

    /// <summary>
    /// Theme full radius, <c>--radius-full</c>.
    /// </summary>
    Full,
}
