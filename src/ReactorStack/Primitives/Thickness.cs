using System.Runtime.InteropServices;

namespace ReactorStack.Primitives;

/// <summary>
/// Padding or margin on the theme spacing scale. One step sets every side. Two steps are horizontal, then vertical. Four steps are left, top, right, and bottom.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct Thickness(
    Spacing Left,
    Spacing Top,
    Spacing Right,
    Spacing Bottom)
{
    /// <summary>
    /// Sets every side to <paramref name="spacing"/>.
    /// </summary>
    public static Thickness From(Spacing spacing) => new(spacing, spacing, spacing, spacing);

    /// <summary>
    /// Sets the left and right sides to <paramref name="horizontal"/> and the top and bottom sides to <paramref name="vertical"/>.
    /// </summary>
    public static Thickness From(Spacing horizontal, Spacing vertical) =>
        new(horizontal, vertical, horizontal, vertical);

    /// <summary>
    /// Sets each side. The order is left, top, right, and bottom.
    /// </summary>
    public static Thickness From(
        Spacing left,
        Spacing top,
        Spacing right,
        Spacing bottom) =>
        new(left, top, right, bottom);

    /// <summary>
    /// Sets the left and right sides. The top and bottom stay <see cref="Spacing.None"/>.
    /// </summary>
    public static Thickness Horizontal(Spacing spacing) =>
        new(spacing, Spacing.None, spacing, Spacing.None);

    /// <summary>
    /// Sets the top and bottom sides. The left and right stay <see cref="Spacing.None"/>.
    /// </summary>
    public static Thickness Vertical(Spacing spacing) =>
        new(Spacing.None, spacing, Spacing.None, spacing);

    /// <summary>
    /// Sets the named sides. A side that is left out stays <see cref="Spacing.None"/>.
    /// </summary>
    public static Thickness Only(
        Spacing left = Spacing.None,
        Spacing top = Spacing.None,
        Spacing right = Spacing.None,
        Spacing bottom = Spacing.None) =>
        new(left, top, right, bottom);

    /// <summary>
    /// A uniform thickness. <paramref name="spacing"/> sets every side.
    /// </summary>
    public static implicit operator Thickness(Spacing spacing)
    {
        return From(spacing);
    }
}
