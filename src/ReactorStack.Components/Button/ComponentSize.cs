namespace ReactorStack.Components.Button;

/// <summary>
/// Padding and type size for a composed button.
/// </summary>
public enum ComponentSize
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
