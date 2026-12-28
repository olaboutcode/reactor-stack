namespace ReactorStack.Primitives;

/// <summary>
/// Maps the short alignment parameters onto <see cref="LayoutOptions"/>.
/// One flag per axis. <c>Center</c> fills an axis that has no flag. No flag means fill.
/// </summary>
internal static class LayoutAlign
{
    public static LayoutOptions Horizontal(bool center, bool start, bool hCenter, bool end, bool fill) =>
        Resolve(center, start, hCenter, end, fill, "horizontal");

    public static LayoutOptions Vertical(bool center, bool start, bool vCenter, bool end, bool fill) =>
        Resolve(center, start, vCenter, end, fill, "vertical");

    private static LayoutOptions Resolve(bool center, bool start, bool axisCenter, bool end, bool fill, string axis)
    {
        var chosen = (start ? 1 : 0) + (axisCenter ? 1 : 0) + (end ? 1 : 0) + (fill ? 1 : 0);
        return chosen > 1
            ? throw new ArgumentException($"Set one {axis} alignment.", axis)
            : start
                ? LayoutOptions.Start
                : axisCenter || (center && chosen == 0)
                    ? LayoutOptions.Center
                    : end
                        ? LayoutOptions.End
                        : LayoutOptions.Fill;
    }
}
