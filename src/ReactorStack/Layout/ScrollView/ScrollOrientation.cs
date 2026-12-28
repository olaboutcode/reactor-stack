namespace ReactorStack.Layout.ScrollView;

/// <summary>
/// Which way a <see cref="ScrollView"/> scrolls. Matches Maui <c>ScrollOrientation</c>.
/// </summary>
public enum ScrollOrientation
{
    /// <summary>
    /// Scroll vertically. The child may be taller than the viewport.
    /// </summary>
    Vertical,

    /// <summary>
    /// Scroll horizontally. The child may be wider than the viewport.
    /// </summary>
    Horizontal,

    /// <summary>
    /// Scroll on both axes.
    /// </summary>
    Both,

    /// <summary>
    /// Do not scroll. Content outside the viewport is clipped.
    /// </summary>
    Neither,
}
