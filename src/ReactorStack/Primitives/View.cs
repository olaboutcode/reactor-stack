using Microsoft.AspNetCore.Components;

using ReactorStack.Layout.AbsoluteLayout;

namespace ReactorStack.Primitives;

/// <summary>
/// Shared parameters for every visual component. This class does not render.
/// </summary>
public abstract class View : ComponentBase
{
    /// <summary>
    /// Place on both axes at the center. An axis flag on one side replaces this for that side.
    /// </summary>
    [Parameter]
    public bool Center { get; set; }

    /// <summary>
    /// Place at the horizontal start.
    /// </summary>
    [Parameter]
    public bool HStart { get; set; }

    /// <summary>
    /// Place at the horizontal center.
    /// </summary>
    [Parameter]
    public bool HCenter { get; set; }

    /// <summary>
    /// Place at the horizontal end.
    /// </summary>
    [Parameter]
    public bool HEnd { get; set; }

    /// <summary>
    /// Stretch across the horizontal axis. This is also the default when no horizontal flag is set.
    /// </summary>
    [Parameter]
    public bool HFill { get; set; }

    /// <summary>
    /// Place at the vertical start.
    /// </summary>
    [Parameter]
    public bool VStart { get; set; }

    /// <summary>
    /// Place at the vertical center.
    /// </summary>
    [Parameter]
    public bool VCenter { get; set; }

    /// <summary>
    /// Place at the vertical end.
    /// </summary>
    [Parameter]
    public bool VEnd { get; set; }

    /// <summary>
    /// Stretch across the vertical axis. This is also the default when no vertical flag is set.
    /// </summary>
    [Parameter]
    public bool VFill { get; set; }

    /// <summary>
    /// Zero-based column. Leave unset and the view flows with the other children.
    /// </summary>
    [Parameter]
    public int? GridColumn { get; set; }

    /// <summary>
    /// Zero-based row. Leave unset and the view flows with the other children.
    /// </summary>
    [Parameter]
    public int? GridRow { get; set; }

    /// <summary>
    /// How many columns this view covers. The default is 1.
    /// </summary>
    [Parameter]
    public int GridColumnSpan { get; set; } = 1;

    /// <summary>
    /// How many rows this view covers. The default is 1.
    /// </summary>
    [Parameter]
    public int GridRowSpan { get; set; } = 1;

    /// <summary>
    /// Position and size inside an absolute layout: x, y, width, and height. Auto keeps that side at the child's size.
    /// </summary>
    [Parameter]
    public string? AbsoluteLayoutBounds { get; set; }

    /// <summary>
    /// Which sides of <see cref="AbsoluteLayoutBounds"/> are fractions of the layout. The default is <see cref="AbsoluteLayoutFlags.None"/>.
    /// </summary>
    [Parameter]
    public AbsoluteLayoutFlags AbsoluteLayoutFlags { get; set; } = AbsoluteLayoutFlags.None;

    /// <summary>
    /// Width request, as a CSS length.
    /// </summary>
    [Parameter]
    public string? Width { get; set; }

    /// <summary>
    /// Height request, as a CSS length.
    /// </summary>
    [Parameter]
    public string? Height { get; set; }

    /// <summary>
    /// When false, the view does not take input. The default is true.
    /// </summary>
    [Parameter]
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Extra Tailwind classes appended after the component classes.
    /// </summary>
    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Extra attributes written on the root element.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
#pragma warning disable MA0016 // Blazor captures unmatched attributes in Dictionary<string, object>.
    public Dictionary<string, object>? AdditionalAttributes { get; set; }
#pragma warning restore MA0016

    /// <summary>
    /// Horizontal alignment resolved from the flags.
    /// </summary>
    protected LayoutOptions Horizontal => LayoutAlign.Horizontal(Center, HStart, HCenter, HEnd, HFill);

    /// <summary>
    /// Vertical alignment resolved from the flags.
    /// </summary>
    protected LayoutOptions Vertical => LayoutAlign.Vertical(Center, VStart, VCenter, VEnd, VFill);

    /// <summary>
    /// Present when this view sits inside an absolute layout.
    /// </summary>
    [CascadingParameter]
    private AbsoluteLayoutScope? AbsoluteScope { get; set; }

    /// <summary>
    /// Grid placement for this view. Null when the view flows in a single cell.
    /// </summary>
    protected string? PlacementStyle => Frame.Placement(GridColumn, GridRow, GridColumnSpan, GridRowSpan);

    /// <summary>
    /// Inline style for grid placement, width, height, and absolute bounds. Null when none of those are set.
    /// </summary>
    protected string? FrameStyle
    {
        get
        {
            var placed = Frame.Join(PlacementStyle, Frame.Size(Width, Height));
            var bounds = AbsoluteLayoutPlacement.Style(AbsoluteLayoutBounds, AbsoluteLayoutFlags, AbsoluteScope is not null);
            return Frame.Join(placed, bounds);
        }
    }
}
