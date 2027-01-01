using Microsoft.AspNetCore.Components;
using ReactorStack.Theme;

namespace ReactorStack.Primitives;

/// <summary>
/// A view that insets its children. Stacks, grids, scroll views, flex layouts, and absolute layouts inherit this.
/// </summary>
public abstract class Layout : View
{
    /// <summary>
    /// Padding inside the layout. A <see cref="Thickness"/> of theme steps. The default is <see cref="SpacingScale.None"/>.
    /// </summary>
    [Parameter]
    public Thickness Padding { get; set; } = SpacingScale.None;

    /// <summary>
    /// When true, children outside the layout are clipped. The default is false.
    /// </summary>
    [Parameter]
    public bool IsClippedToBounds { get; set; }

    /// <summary>
    /// Inline style for placement, size, and the shared visual properties. Clipping sets <c>overflow: hidden</c>.
    /// </summary>
    protected override string? FrameStyle => Paint(IsClippedToBounds);
}
