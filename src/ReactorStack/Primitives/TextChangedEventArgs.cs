namespace ReactorStack.Primitives;

/// <summary>
/// The previous and next text of an <see cref="InputView"/>.
/// </summary>
public sealed class TextChangedEventArgs : EventArgs
{
    /// <summary>
    /// Creates the arguments for a text change.
    /// </summary>
    public TextChangedEventArgs(string? oldTextValue, string? newTextValue)
    {
        OldTextValue = oldTextValue;
        NewTextValue = newTextValue;
    }

    /// <summary>
    /// The text before the change.
    /// </summary>
    public string? OldTextValue { get; }

    /// <summary>
    /// The text after the change.
    /// </summary>
    public string? NewTextValue { get; }
}
