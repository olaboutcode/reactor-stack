namespace ReactorStack.Theme;

/// <summary>
/// Size steps. Sm, Md, and Lg step the padding and the type. Icon is square.
/// </summary>
public enum SizingScale
{
    /// <summary>
    /// Horizontal padding from <c>--spacing-sm</c>, vertical padding from <c>--spacing-xs</c>, and <c>text-sm</c>.
    /// </summary>
    Sm,

    /// <summary>
    /// Horizontal padding from <c>--spacing-md</c>, vertical padding from <c>--spacing-sm</c>, and <c>text-base</c>.
    /// </summary>
    Md,

    /// <summary>
    /// Horizontal padding from <c>--spacing-lg</c>, vertical padding from <c>--spacing-sm</c>, and <c>text-lg</c>.
    /// </summary>
    Lg,

    /// <summary>
    /// Equal padding from <c>--spacing-sm</c>, at least as wide as it is tall.
    /// </summary>
    Icon,
}
