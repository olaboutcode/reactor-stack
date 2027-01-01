using Microsoft.AspNetCore.Components;

namespace ReactorStack.Components.Card;

/// <summary>
/// A card label. The title and the description inherit this.
/// </summary>
public abstract class CardText : CardBase
{
    /// <summary>
    /// The text.
    /// </summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>
    /// Heading level from 1 through 6. Leave unset and the text is a paragraph.
    /// </summary>
    [Parameter]
    public int? Heading { get; set; }

    /// <summary>
    /// Color of the text. A CSS color. Leave unset and the text keeps the theme foreground.
    /// </summary>
    [Parameter]
    public string? TextColor { get; set; }

    /// <summary>
    /// Size of the text, in pixels. Leave unset and the text keeps its size class.
    /// </summary>
    [Parameter]
    public double? FontSize { get; set; }

    /// <summary>
    /// Line height as a multiplier of the font size. Leave unset and the line height stays normal.
    /// </summary>
    [Parameter]
    public double? LineHeight { get; set; }
}
