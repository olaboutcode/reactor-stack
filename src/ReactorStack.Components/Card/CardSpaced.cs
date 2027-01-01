using Microsoft.AspNetCore.Components;

using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Components.Card;

/// <summary>
/// A card piece that stacks its children with a theme spacing step.
/// </summary>
public abstract class CardSpaced : CardSlot
{
    /// <summary>
    /// Gap between children. The default is <see cref="SpacingScale.None"/>.
    /// </summary>
    [Parameter]
    public SpacingScale Spacing { get; set; } = SpacingScale.None;
}
