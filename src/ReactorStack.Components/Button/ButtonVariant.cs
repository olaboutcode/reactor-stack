namespace ReactorStack.Components.Button;

/// <summary>
/// Paint for a composed button.
/// </summary>
public enum ButtonVariant
{
    /// <summary>
    /// Primary fill and primary foreground.
    /// </summary>
    Default,

    /// <summary>
    /// Transparent fill with a border.
    /// </summary>
    Outline,

    /// <summary>
    /// Transparent fill that tints on hover.
    /// </summary>
    Ghost,

    /// <summary>
    /// Destructive fill and destructive foreground.
    /// </summary>
    Destructive,

    /// <summary>
    /// Primary text with an underline on hover.
    /// </summary>
    Link,
}
