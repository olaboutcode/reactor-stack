using Microsoft.AspNetCore.Components;

namespace ReactorStack.Primitives;

/// <summary>
/// A view that insets its children. Stacks, grids, scroll views, flex layouts, and absolute layouts inherit this.
/// </summary>
public abstract class Layout : View
{
    /// <summary>
    /// Padding inside the layout, on every side. The default is <see cref="LayoutSpacing.None"/>.
    /// </summary>
    [Parameter]
    public LayoutSpacing Padding { get; set; } = LayoutSpacing.None;
}
