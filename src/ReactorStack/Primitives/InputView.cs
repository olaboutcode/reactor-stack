using Microsoft.AspNetCore.Components;

namespace ReactorStack.Primitives;

/// <summary>
/// A view that edits text. Entry, editor, and search bar inherit this.
/// </summary>
public abstract class InputView : View
{
    /// <summary>
    /// The current text.
    /// </summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>
    /// Text shown while <see cref="Text"/> is empty.
    /// </summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>
    /// Maximum number of characters. The default is <see cref="int.MaxValue"/>.
    /// </summary>
    [Parameter]
    public int MaxLength { get; set; } = int.MaxValue;

    /// <summary>
    /// When true, the text cannot be edited. The default is false.
    /// </summary>
    [Parameter]
    public bool IsReadOnly { get; set; }

    /// <summary>
    /// Raised when the text changes.
    /// </summary>
    [Parameter]
    public EventCallback<TextChangedEventArgs> OnTextChanged { get; set; }
}
