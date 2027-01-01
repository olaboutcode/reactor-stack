using System.Runtime.InteropServices;
using ReactorStack.Theme;

namespace ReactorStack.Primitives;

/// <summary>
/// Padding or margin on the theme spacing scale. One step sets every side. Two steps are horizontal, then vertical. Four steps are left, top, right, and bottom.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct Thickness(
    SpacingScale Left,
    SpacingScale Top,
    SpacingScale Right,
    SpacingScale Bottom)
{
    /// <summary>
    /// Sets every side to <paramref name="spacing"/>.
    /// </summary>
    public static Thickness From(SpacingScale spacing) => new(spacing, spacing, spacing, spacing);

    /// <summary>
    /// Sets the left and right sides to <paramref name="horizontal"/> and the top and bottom sides to <paramref name="vertical"/>.
    /// </summary>
    public static Thickness From(SpacingScale horizontal, SpacingScale vertical) =>
        new(horizontal, vertical, horizontal, vertical);

    /// <summary>
    /// Sets each side. The order is left, top, right, and bottom.
    /// </summary>
    public static Thickness From(
        SpacingScale left,
        SpacingScale top,
        SpacingScale right,
        SpacingScale bottom) =>
        new(left, top, right, bottom);

    /// <summary>
    /// Sets the left and right sides. The top and bottom stay <see cref="SpacingScale.None"/>.
    /// </summary>
    public static Thickness Horizontal(SpacingScale spacing) =>
        new(spacing, SpacingScale.None, spacing, SpacingScale.None);

    /// <summary>
    /// Sets the top and bottom sides. The left and right stay <see cref="SpacingScale.None"/>.
    /// </summary>
    public static Thickness Vertical(SpacingScale spacing) =>
        new(SpacingScale.None, spacing, SpacingScale.None, spacing);

    /// <summary>
    /// Sets the named sides. A side that is left out stays <see cref="SpacingScale.None"/>.
    /// </summary>
    public static Thickness Only(
        SpacingScale left = SpacingScale.None,
        SpacingScale top = SpacingScale.None,
        SpacingScale right = SpacingScale.None,
        SpacingScale bottom = SpacingScale.None) =>
        new(left, top, right, bottom);

    /// <summary>
    /// A uniform thickness. <paramref name="spacing"/> sets every side.
    /// </summary>
    public static implicit operator Thickness(SpacingScale spacing)
    {
        return From(spacing);
    }
}
