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

    /// <summary>
    /// Color of the text. A CSS color. Leave unset and the text keeps the theme foreground.
    /// </summary>
    [Parameter]
    public string? TextColor { get; set; }

    /// <summary>
    /// CSS font-family list. Leave unset and the control keeps its family.
    /// </summary>
    [Parameter]
    public string? FontFamily { get; set; }

    /// <summary>
    /// Size of the text, in pixels. Leave unset and the control keeps its size class.
    /// </summary>
    [Parameter]
    public double? FontSize { get; set; }

    /// <summary>
    /// Weight and style of the text. Leave unset and the control keeps its weight.
    /// </summary>
    [Parameter]
    public FontAttributes? FontAttributes { get; set; }

    /// <summary>
    /// Extra space between characters, in pixels.
    /// </summary>
    [Parameter]
    public double? CharacterSpacing { get; set; }

    /// <summary>
    /// Letter case. Leave unset and the text stays as written.
    /// </summary>
    [Parameter]
    public TextTransform? TextTransform { get; set; }

    /// <summary>
    /// Color of the placeholder. A CSS color. Leave unset and the placeholder stays muted.
    /// </summary>
    [Parameter]
    public string? PlaceholderColor { get; set; }
}
