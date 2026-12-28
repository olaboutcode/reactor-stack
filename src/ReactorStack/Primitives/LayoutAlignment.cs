namespace ReactorStack.Primitives;

/// <summary>
/// Where a view sits on one axis. This is Maui <c>LayoutAlignment</c>.
/// </summary>
[Flags]
public enum LayoutAlignment
{
    /// <summary>
    /// The start of an alignment. Usually the top or left.
    /// </summary>
    Start = 0,

    /// <summary>
    /// The center of an alignment.
    /// </summary>
    Center = 1,

    /// <summary>
    /// The end of an alignment. Usually the bottom or right.
    /// </summary>
    End = 2,

    /// <summary>
    /// Fill the area given to the view.
    /// </summary>
    Fill = 3,
}
