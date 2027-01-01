using Microsoft.AspNetCore.Components;

namespace ReactorStack.Components.Card;

/// <summary>
/// A card piece that hosts child content.
/// </summary>
public abstract class CardSlot : CardBase
{
    /// <summary>
    /// The content inside this piece.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
