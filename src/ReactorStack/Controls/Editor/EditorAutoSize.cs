namespace ReactorStack.Controls.Editor;

/// <summary>
/// How an <see cref="Editor"/> chooses its height.
/// </summary>
public enum EditorAutoSize
{
    /// <summary>
    /// Keep the height. Extra text scrolls.
    /// </summary>
    Disabled,

    /// <summary>
    /// Grow and shrink with the text.
    /// </summary>
    TextChanges,
}
