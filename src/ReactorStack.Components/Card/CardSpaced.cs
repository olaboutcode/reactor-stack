using Microsoft.AspNetCore.Components;

using ReactorStack.Primitives;

namespace ReactorStack.Components.Card;

/// <summary>
/// A card piece that stacks its children with a theme spacing step.
/// </summary>
public abstract class CardSpaced : CardSlot
{
    /// <summary>
    /// Gap between children. The default is <see cref="LayoutSpacing.None"/>.
    /// </summary>
    [Parameter]
    public LayoutSpacing Spacing { get; set; } = LayoutSpacing.None;
}
