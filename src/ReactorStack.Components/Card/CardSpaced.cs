using Microsoft.AspNetCore.Components;

namespace ReactorStack.Components.Card;

/// <summary>
/// A card piece that stacks its children with a theme spacing step.
/// </summary>
public abstract class CardSpaced<TSpacing> : CardSlot
    where TSpacing : struct, Enum
{
    /// <summary>
    /// Gap between children. The default adds no gap.
    /// </summary>
    [Parameter]
    public TSpacing Spacing { get; set; }
}
