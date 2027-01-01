using Microsoft.AspNetCore.Components;

using ReactorStack.Primitives;
using ReactorStack.Theme;

namespace ReactorStack.Components.Card;

/// <summary>
/// Shared parameters for a card piece. This class does not render.
/// </summary>
public abstract class CardBase : ComponentBase
{
    /// <summary>
    /// Padding inside the piece. A <see cref="Thickness"/> of theme steps. The default is <see cref="SpacingScale.None"/>.
    /// </summary>
    [Parameter]
    public Thickness Padding { get; set; } = SpacingScale.None;

    /// <summary>
    /// Zero-based column. Leave unset and the piece flows with the other children.
    /// </summary>
    [Parameter]
    public int? GridColumn { get; set; }

    /// <summary>
    /// Zero-based row. Leave unset and the piece flows with the other children.
    /// </summary>
    [Parameter]
    public int? GridRow { get; set; }

    /// <summary>
    /// How many columns the piece covers. The default is 1.
    /// </summary>
    [Parameter]
    public int GridColumnSpan { get; set; } = 1;

    /// <summary>
    /// How many rows the piece covers. The default is 1.
    /// </summary>
    [Parameter]
    public int GridRowSpan { get; set; } = 1;

    /// <summary>
    /// Extra Tailwind classes passed through to the base component.
    /// </summary>
    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Extra attributes written on the root element.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }
}
