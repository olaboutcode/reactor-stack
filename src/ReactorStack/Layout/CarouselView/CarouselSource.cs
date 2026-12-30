using System.Collections;
using System.Globalization;

namespace ReactorStack.Layout.CarouselView;

/// <summary>
/// Reads <c>ItemsSource</c> and checks that <c>Position</c> and <c>CurrentItem</c> name the same page.
/// </summary>
internal static class CarouselSource
{
    /// <summary>
    /// Reads the items. Null is an empty list.
    /// </summary>
    public static IReadOnlyList<TItem> Read<TItem>(IEnumerable? itemsSource)
    {
        if (itemsSource is null)
        {
            return [];
        }

        var items = new List<TItem>();
        foreach (var entry in itemsSource)
        {
            items.Add(Item<TItem>(entry));
        }

        return items;
    }

    /// <summary>
    /// Text for an item when no template is set.
    /// </summary>
    public static string Text<TItem>(TItem item) => item is null ? "" : Convert.ToString(item, CultureInfo.InvariantCulture) ?? "";

    /// <summary>
    /// The index to show. An empty source stays at 0 with no current item.
    /// </summary>
    public static int Index<TItem>(IReadOnlyList<TItem> items, int position, TItem? current) => items.Count == 0 ? Empty(position, current) : Filled(items, position, current);

    /// <summary>
    /// Pages in scroll order. <paramref name="loop"/> repeats the last item before the first and the first item after the last.
    /// </summary>
    public static IReadOnlyList<CarouselSlot<TItem>> Slots<TItem>(IReadOnlyList<TItem> items, bool loop)
    {
        if (items.Count == 0)
        {
            return [];
        }

        var slots = new List<CarouselSlot<TItem>>();
        if (loop && items.Count > 1)
        {
            slots.Add(new CarouselSlot<TItem>(items.Count - 1, items[^1], true));
        }

        for (var index = 0; index < items.Count; index++)
        {
            slots.Add(new CarouselSlot<TItem>(index, items[index], false));
        }

        if (loop && items.Count > 1)
        {
            slots.Add(new CarouselSlot<TItem>(0, items[0], true));
        }

        return slots;
    }

    private static int Empty<TItem>(int position, TItem? current)
    {
        return position != 0
            ? throw new ArgumentOutOfRangeException(nameof(position), position, "Position is an item.")
            : current is null
                ? 0
                : throw new ArgumentException("Current item is an item.", nameof(current));
    }

    private static int Filled<TItem>(IReadOnlyList<TItem> items, int position, TItem? current)
    {
        return position < 0 || position >= items.Count
            ? throw new ArgumentOutOfRangeException(nameof(position), position, "Position is an item.")
            : current is null || EqualityComparer<TItem>.Default.Equals(current, items[position])
                ? position
                : throw new ArgumentException("Position and current item stay together.", nameof(current));
    }

    private static TItem Item<TItem>(object? entry)
    {
        return entry switch
        {
            null when default(TItem) is null => default!,
            TItem item => item,
            _ => throw new ArgumentException("An item is a TItem.", nameof(entry)),
        };
    }
}
