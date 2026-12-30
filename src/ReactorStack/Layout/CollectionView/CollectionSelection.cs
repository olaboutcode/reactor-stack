namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Selection changes and the remaining-items signal.
/// </summary>
internal static class CollectionSelection
{
    /// <summary>
    /// True when the two items are the same.
    /// </summary>
    public static bool Same<TItem>(TItem selected, TItem item) =>
        EqualityComparer<TItem>.Default.Equals(selected, item);

    /// <summary>
    /// The previous single selection. Null is an empty selection.
    /// </summary>
    public static IReadOnlyList<TItem> Previous<TItem>(TItem? selected) =>
        selected is null ? [] : [selected];

    /// <summary>
    /// One chosen item.
    /// </summary>
    public static IReadOnlyList<TItem> Chosen<TItem>(TItem item) => [item];

    /// <summary>
    /// A copy of the multiple selection.
    /// </summary>
    public static IReadOnlyList<TItem> Copy<TItem>(IEnumerable<TItem>? items) =>
        items is null ? [] : items.ToList();

    /// <summary>
    /// Toggles one item in the multiple selection.
    /// </summary>
    public static IReadOnlyList<TItem> Toggle<TItem>(IEnumerable<TItem>? selected, TItem item)
    {
        var next = selected?.ToList() ?? [];
        var index = next.FindIndex(candidate => Same(candidate, item));
        if (index >= 0)
        {
            next.RemoveAt(index);
        }
        else
        {
            next.Add(item);
        }

        return next;
    }

    /// <summary>
    /// True when the item is part of the current selection.
    /// </summary>
    public static bool IsSelected<TItem>(SelectionMode mode, TItem? selected, IEnumerable<TItem>? selectedItems, TItem item) =>
        mode switch
        {
            SelectionMode.None => false,
            SelectionMode.Single => selected is not null && Same(selected, item),
            SelectionMode.Multiple => Contains(selectedItems, item),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Selection is not a selection mode."),
        };

    /// <summary>
    /// The next focused index for a key. An unknown key keeps the current index.
    /// </summary>
    public static int Move(int current, int count, string key)
    {
        if (count <= 0)
        {
            return -1;
        }

        var next = key switch
        {
            "ArrowDown" or "ArrowRight" => current < 0 ? 0 : current + 1,
            "ArrowUp" or "ArrowLeft" => current < 0 ? 0 : current - 1,
            "Home" => 0,
            "End" => count - 1,
            _ => current,
        };

        return Math.Clamp(next, 0, count - 1);
    }

    /// <summary>
    /// True when the items left past the viewport should raise the threshold callback.
    /// </summary>
    public static bool Raise(int remaining, int threshold, bool armed) =>
        threshold >= 0 && armed && remaining <= threshold;

    private static bool Contains<TItem>(IEnumerable<TItem>? items, TItem item)
    {
        if (items is null)
        {
            return false;
        }

        foreach (var candidate in items)
        {
            if (Same(candidate, item))
            {
                return true;
            }
        }

        return false;
    }
}
