using System.Collections;
using System.Globalization;

namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// Reads <c>ItemsSource</c> into sections. A flat source is one section. A grouped source is one section per group.
/// </summary>
internal static class CollectionSource
{
    /// <summary>
    /// Reads the source. Null is an empty sheet.
    /// </summary>
    public static CollectionSheet<TItem, TGroup> Read<TItem, TGroup>(IEnumerable? itemsSource, bool grouped)
    {
        return itemsSource is null
            ? CollectionSheet<TItem, TGroup>.Empty
            : grouped
                ? ReadGrouped<TItem, TGroup>(itemsSource)
                : ReadFlat<TItem, TGroup>(itemsSource);
    }

    /// <summary>
    /// Text for an item when no template is set.
    /// </summary>
    public static string Text<TItem>(TItem item) => item is null ? "" : Convert.ToString(item, CultureInfo.InvariantCulture) ?? "";

    private static CollectionSheet<TItem, TGroup> ReadFlat<TItem, TGroup>(IEnumerable itemsSource)
    {
        var items = new List<TItem>();
        foreach (var entry in itemsSource)
        {
            items.Add(Item<TItem>(entry));
        }

        var section = new CollectionSection<TItem, TGroup>(0, default, false, items, Mutable(itemsSource));
        return new CollectionSheet<TItem, TGroup>([section]);
    }

    private static CollectionSheet<TItem, TGroup> ReadGrouped<TItem, TGroup>(IEnumerable itemsSource)
    {
        var sections = new List<CollectionSection<TItem, TGroup>>();
        var index = 0;
        foreach (var entry in itemsSource)
        {
            if (entry is not TGroup group)
            {
                throw new ArgumentException("A group is a TGroup.", nameof(itemsSource));
            }

            sections.Add(new CollectionSection<TItem, TGroup>(index, group, true, Children<TItem>(group), Mutable(group)));
            index++;
        }

        return new CollectionSheet<TItem, TGroup>(sections);
    }

    private static List<TItem> Children<TItem>(object group)
    {
        if (group is IEnumerable<TItem> typed)
        {
            return [.. typed];
        }

        if (group is not IEnumerable enumerable)
        {
            throw new ArgumentException("A group enumerates its items.", nameof(group));
        }

        var items = new List<TItem>();
        foreach (var entry in enumerable)
        {
            items.Add(Item<TItem>(entry));
        }

        return items;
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

    private static IList? Mutable(object source) =>
        source is IList list && !list.IsFixedSize ? list : null;
}
