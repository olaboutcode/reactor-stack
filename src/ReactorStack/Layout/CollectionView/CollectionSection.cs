using System.Collections;

namespace ReactorStack.Layout.CollectionView;

/// <summary>
/// One group of items, or the only section when the collection is not grouped.
/// </summary>
internal sealed class CollectionSection<TItem, TGroup>
{
    /// <summary>
    /// Creates a section. <paramref name="mutable"/> is the list a drag reorders.
    /// </summary>
    public CollectionSection(int index, TGroup? group, bool hasGroup, IReadOnlyList<TItem> items, IList? mutable)
    {
        Index = index;
        Group = group;
        HasGroup = hasGroup;
        Items = items;
        Mutable = mutable;
    }

    /// <summary>
    /// Position of this section in the source.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// The group model. Null when the collection is not grouped.
    /// </summary>
    public TGroup? Group { get; }

    /// <summary>
    /// True when <see cref="Group"/> is a real group.
    /// </summary>
    public bool HasGroup { get; }

    /// <summary>
    /// Items in source order.
    /// </summary>
    public IReadOnlyList<TItem> Items { get; }

    /// <summary>
    /// The source list, when a drag can move its items.
    /// </summary>
    public IList? Mutable { get; }
}
