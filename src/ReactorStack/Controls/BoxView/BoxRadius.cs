namespace ReactorStack.Controls.BoxView;

/// <summary>
/// Corner radius for a <see cref="BoxView"/>. None is a square, matching a Maui BoxView.
/// </summary>
public enum BoxRadius
{
    /// <summary>
    /// Square corners.
    /// </summary>
    None,

    /// <summary>
    /// Theme small radius.
    /// </summary>
    Sm,

    /// <summary>
    /// Theme medium radius.
    /// </summary>
    Md,

    /// <summary>
    /// Theme large radius.
    /// </summary>
    Lg,

    /// <summary>
    /// Theme full radius.
    /// </summary>
    Full,
}
