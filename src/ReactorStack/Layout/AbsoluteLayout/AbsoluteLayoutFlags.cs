namespace ReactorStack.Layout.AbsoluteLayout;

/// <summary>
/// Which sides of an absolute layout bound are fractions of the layout.
/// </summary>
[Flags]
#pragma warning disable CA1711 // MauiReactor and MAUI use this name.
public enum AbsoluteLayoutFlags
{
    /// <summary>
    /// Every side is an absolute length. This is the default.
    /// </summary>
    None = 0,

    /// <summary>
    /// X is a fraction of the layout width.
    /// </summary>
    XProportional = 1 << 0,

    /// <summary>
    /// Y is a fraction of the layout height.
    /// </summary>
    YProportional = 1 << 1,

    /// <summary>
    /// Width is a fraction of the layout width.
    /// </summary>
    WidthProportional = 1 << 2,

    /// <summary>
    /// Height is a fraction of the layout height.
    /// </summary>
    HeightProportional = 1 << 3,

    /// <summary>
    /// X and Y are fractions of the layout.
    /// </summary>
    PositionProportional = XProportional | YProportional,

    /// <summary>
    /// Width and height are fractions of the layout.
    /// </summary>
    SizeProportional = WidthProportional | HeightProportional,

    /// <summary>
    /// Every side is a fraction of the layout.
    /// </summary>
    All = XProportional | YProportional | WidthProportional | HeightProportional,
}
#pragma warning restore CA1711
