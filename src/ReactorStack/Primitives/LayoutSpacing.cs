namespace ReactorStack.Primitives;

/// <summary>
/// A step on the theme spacing scale. None adds no gap, padding, or margin.
/// </summary>
public enum LayoutSpacing
{
    /// <summary>
    /// No gap, padding, or margin class.
    /// </summary>
    None,

    /// <summary>
    /// The theme <c>--spacing-xs</c> step.
    /// </summary>
    Xs,

    /// <summary>
    /// The theme <c>--spacing-sm</c> step.
    /// </summary>
    Sm,

    /// <summary>
    /// The theme <c>--spacing-md</c> step.
    /// </summary>
    Md,

    /// <summary>
    /// The theme <c>--spacing-lg</c> step.
    /// </summary>
    Lg,

    /// <summary>
    /// The theme <c>--spacing-xl</c> step.
    /// </summary>
    Xl,
}
